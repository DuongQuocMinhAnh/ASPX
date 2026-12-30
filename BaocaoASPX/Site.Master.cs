using System;
using System.Web;
using System.Web.UI;
using BaocaoASPX.Controllers;

namespace BaocaoASPX
{
    public partial class SiteMaster : MasterPage
    {
        public bool HeroHeader { get; set; }

        public int CartCount
        {
            get
            {
                if (Session != null && Session["CartCount"] != null)
                {
                    int c;
                    if (int.TryParse(Session["CartCount"].ToString(), out c)) return c;
                }
                return 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            using (var cat = new CatalogService())
            {
                rptNavCategories.DataSource = cat.GetActiveCategories();
                rptNavCategories.DataBind();
            }

            if (Session != null && Session["UserName"] != null)
            {
                phLoggedIn.Visible = true;
                phLoggedOut.Visible = false;
                litUserName.Text = Server.HtmlEncode(Convert.ToString(Session["UserName"]));
            }
            else
            {
                phLoggedIn.Visible = false;
                phLoggedOut.Visible = true;
            }

            if (!IsPostBack && Request.QueryString["keyword"] != null)
            {
                txtGlobalSearch.Text = Request.QueryString["keyword"];
            }
        }

        protected void btnGlobalSearch_Click(object sender, EventArgs e)
        {
            string kw = (txtGlobalSearch.Text ?? string.Empty).Trim();
            Response.Redirect("~/Products.aspx" + (string.IsNullOrEmpty(kw) ? string.Empty : "?keyword=" + HttpUtility.UrlEncode(kw)));
        }
    }
}
