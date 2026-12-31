using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using BaocaoASPX.Controllers;

namespace BaocaoASPX.Admin
{
    public partial class UsersPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindUsers();
        }

        private void BindUsers()
        {
            using (var svc = new AdminService())
            {
                rptUsers.DataSource = svc.GetUsers(txtSearch.Text);
                rptUsers.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindUsers();
        }

        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int targetId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out targetId)) return;

            var master = Master as AdminMaster;
            int adminId = master != null && master.CurrentAdmin != null ? master.CurrentAdmin.UserId : 0;
            if (adminId <= 0)
            {
                litAlert.Text = "<div class='badge b-danger' style='display:block;padding:10px 14px;border-radius:6px;margin-bottom:14px;font-size:0.84rem;'>Phiên đăng nhập quản trị không hợp lệ. Vui lòng đăng nhập lại.</div>";
                return;
            }

            using (var svc = new AdminService())
            {
                ServiceResult res = e.CommandName == "ToggleLock"
                    ? svc.ToggleLockUser(adminId, targetId)
                    : e.CommandName == "SoftDelete"
                        ? svc.SoftDeleteUser(adminId, targetId)
                        : null;

                if (res != null)
                {
                    litAlert.Text = string.Format("<div class='badge {0}' style='display:block;padding:10px 14px;border-radius:6px;margin-bottom:14px;font-size:0.84rem;'>{1}</div>",
                        res.Success ? "b-ok" : "b-danger", Server.HtmlEncode(res.Message));
                }
                BindUsers();
            }
        }
    }
}