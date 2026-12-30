using System;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;
using BaocaoASPX.Models;

namespace BaocaoASPX.Controllers.Helpers
{
    /// <summary>
    /// Kiểm tra quyền Admin/SuperAdmin trực tiếp từ DB (đảm bảo khóa/xóa có hiệu lực ngay),
    /// tự đồng bộ lại Session và tách rõ luồng chưa đăng nhập / bị khóa / sai quyền.
    /// </summary>
    public class AdminAuthorizeAttribute : AuthorizeAttribute
    {
        private const string AuthFailureReasonKey = "AdminAuthFailureReason";
        private const string ReasonUnauthenticated = "UNAUTHENTICATED";
        private const string ReasonForbidden = "FORBIDDEN";
        private const string ReasonAccountInactive = "INACTIVE";

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            if (httpContext == null || httpContext.User == null || httpContext.User.Identity == null || !httpContext.User.Identity.IsAuthenticated)
            {
                if (httpContext != null)
                {
                    httpContext.Items[AuthFailureReasonKey] = ReasonUnauthenticated;
                }
                return false;
            }

            string email = (httpContext.User.Identity.Name ?? string.Empty).Trim().ToLower();
            if (string.IsNullOrEmpty(email))
            {
                httpContext.Items[AuthFailureReasonKey] = ReasonUnauthenticated;
                return false;
            }

            using (var db = new SageTechDbContext())
            {
                var user = db.Users
                    .AsNoTracking()
                    .FirstOrDefault(u => u.Email.ToLower() == email);

                if (user == null || user.IsDeleted || !user.IsActive)
                {
                    httpContext.Items[AuthFailureReasonKey] = ReasonAccountInactive;
                    return false;
                }

                bool isAdmin = string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(user.Role, "SuperAdmin", StringComparison.OrdinalIgnoreCase);

                if (!isAdmin)
                {
                    httpContext.Items[AuthFailureReasonKey] = ReasonForbidden;
                    return false;
                }

                if (httpContext.Session != null)
                {
                    httpContext.Session["UserId"] = user.UserId;
                    httpContext.Session["UserEmail"] = user.Email;
                    httpContext.Session["UserName"] = user.FullName;
                    httpContext.Session["FullName"] = user.FullName;
                    httpContext.Session["UserRole"] = user.Role;
                    httpContext.Session["Role"] = user.Role;
                }

                return true;
            }
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            var httpContext = filterContext.HttpContext;
            string reason = httpContext.Items[AuthFailureReasonKey] as string ?? ReasonUnauthenticated;
            bool isAjax = httpContext.Request.IsAjaxRequest();

            if (reason == ReasonForbidden)
            {
                if (isAjax)
                {
                    httpContext.Response.StatusCode = 403;
                    httpContext.Response.TrySkipIisCustomErrors = true;
                    filterContext.Result = new JsonResult
                    {
                        Data = new { success = false, message = "Bạn không có quyền truy cập khu vực quản trị." },
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet
                    };
                    return;
                }

                filterContext.Controller.TempData["Error"] = "Bạn không có quyền truy cập khu vực quản trị.";
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
                {
                    { "area", "" },
                    { "controller", "Home" },
                    { "action", "Index" }
                });
                return;
            }

            if (reason == ReasonAccountInactive)
            {
                FormsAuthentication.SignOut();
                if (httpContext.Session != null)
                {
                    httpContext.Session.Remove("UserId");
                    httpContext.Session.Remove("UserEmail");
                    httpContext.Session.Remove("UserName");
                    httpContext.Session.Remove("FullName");
                    httpContext.Session.Remove("UserRole");
                    httpContext.Session.Remove("Role");
                }
                filterContext.Controller.TempData["Error"] = "Tài khoản quản trị của bạn đã bị khóa hoặc ngừng hoạt động.";
            }

            if (isAjax)
            {
                httpContext.Response.StatusCode = 401;
                httpContext.Response.TrySkipIisCustomErrors = true;
                filterContext.Result = new JsonResult
                {
                    Data = new { success = false, message = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại." },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
                return;
            }

            string returnUrl = httpContext.Request.Url != null ? httpContext.Request.Url.PathAndQuery : "/Admin/Dashboard";
            filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary
            {
                { "area", "" },
                { "controller", "Account" },
                { "action", "Login" },
                { "returnUrl", returnUrl }
            });
        }
    }
}