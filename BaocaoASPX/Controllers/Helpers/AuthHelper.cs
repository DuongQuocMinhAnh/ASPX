using System;
using System.Linq;
using System.Web;
using System.Web.Security;
using BaocaoASPX.Models;

namespace BaocaoASPX.Controllers.Helpers
{
    /// <summary>
    /// Helper xác thực & phân quyền trực tiếp từ DB cho Web Forms (Master Page & Code-Behind).
    /// </summary>
    public static class AuthHelper
    {
        public static Users GetCurrentUser(HttpContext context, bool syncSession = true)
        {
            if (context == null || context.User == null || context.User.Identity == null || !context.User.Identity.IsAuthenticated)
            {
                return null;
            }

            string email = (context.User.Identity.Name ?? string.Empty).Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(email))
            {
                return null;
            }

            using (var db = new SageTechDbContext())
            {
                var user = db.Users
                    .AsNoTracking()
                    .FirstOrDefault(u => u.Email.ToLower() == email && !u.IsDeleted && u.IsActive);

                if (user != null && syncSession && context.Session != null)
                {
                    SetUserSession(context, user);
                }

                return user;
            }
        }

        public static bool IsAdminRole(string role)
        {
            string normalized = (role ?? string.Empty).Trim();
            return string.Equals(normalized, "Admin", StringComparison.OrdinalIgnoreCase)
                || string.Equals(normalized, "SuperAdmin", StringComparison.OrdinalIgnoreCase)
                || string.Equals(normalized, "Super Admin", StringComparison.OrdinalIgnoreCase);
        }

        public static void SetUserSession(HttpContext context, Users user)
        {
            if (context == null || context.Session == null || user == null)
            {
                return;
            }
            context.Session["UserId"] = user.UserId;
            context.Session["UserEmail"] = user.Email;
            context.Session["UserName"] = user.FullName;
            context.Session["FullName"] = user.FullName;
            context.Session["UserRole"] = user.Role;
            context.Session["Role"] = user.Role;
        }

        public static void ClearUserSession(HttpContext context)
        {
            if (context == null || context.Session == null)
            {
                return;
            }
            context.Session.Remove("UserId");
            context.Session.Remove("UserEmail");
            context.Session.Remove("UserName");
            context.Session.Remove("FullName");
            context.Session.Remove("UserRole");
            context.Session.Remove("Role");
        }

        public static Users RequireAdminOrRedirect(HttpContext context)
        {
            if (context == null)
            {
                return null;
            }

            if (context.User == null || context.User.Identity == null || !context.User.Identity.IsAuthenticated)
            {
                string returnUrl = context.Request != null && context.Request.Url != null
                    ? context.Request.Url.PathAndQuery
                    : "/Admin/Dashboard.aspx";
                context.Response.Redirect("~/Login.aspx?returnUrl=" + HttpUtility.UrlEncode(returnUrl), true);
                return null;
            }

            var user = GetCurrentUser(context, true);
            if (user == null)
            {
                FormsAuthentication.SignOut();
                ClearUserSession(context);
                if (context.Session != null)
                {
                    context.Session["FlashError"] = "Tài khoản của bạn đã bị khóa hoặc ngừng hoạt động.";
                }
                context.Response.Redirect("~/Login.aspx", true);
                return null;
            }

            if (!IsAdminRole(user.Role))
            {
                if (context.Session != null)
                {
                    context.Session["FlashError"] = "Bạn không có quyền truy cập khu vực quản trị.";
                }
                context.Response.Redirect("~/Default.aspx", true);
                return null;
            }

            return user;
        }

        public static Users RequireUserOrRedirect(HttpContext context)
        {
            if (context == null)
            {
                return null;
            }

            var user = GetCurrentUser(context, true);
            if (user == null)
            {
                FormsAuthentication.SignOut();
                ClearUserSession(context);
                string returnUrl = context.Request != null && context.Request.Url != null
                    ? context.Request.Url.PathAndQuery
                    : "/Default.aspx";
                context.Response.Redirect("~/Login.aspx?returnUrl=" + HttpUtility.UrlEncode(returnUrl), true);
                return null;
            }

            return user;
        }

        public static bool IsSafeLocalUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }
            return (url.StartsWith("/") && !url.StartsWith("//") && !url.StartsWith("/\\"))
                || (url.StartsWith("~/") && !url.StartsWith("~//") && !url.StartsWith("~/\\"));
        }

        public static string FormatVnd(decimal value)
        {
            return string.Format(new System.Globalization.CultureInfo("vi-VN"), "{0:N0} ₫", value);
        }
    }
}