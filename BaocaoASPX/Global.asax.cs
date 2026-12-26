using System.Data.Entity;
using System.Web.Mvc;
using System.Web.Routing;
using BaocaoASPX.Models;

namespace BaocaoASPX
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteRegistrationHelper.Routes);
            BundleConfig.RegisterBundles();

            // Cấu hình Entity Framework Code First tự động tạo/cập nhật DB nếu model thay đổi
            Database.SetInitializer(new CreateDatabaseIfNotExists<TechStoreDbContext>());
        }
    }

    internal static class RouteRegistrationHelper
    {
        public static RouteCollection Routes => RouteTable.Routes;
    }
}
