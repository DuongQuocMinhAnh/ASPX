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

            // EF Code First: tự tạo database SageTechDB và seed dữ liệu mẫu nếu chưa tồn tại
            Database.SetInitializer(new SageTechDbInitializer());
        }
    }

    internal static class RouteRegistrationHelper
    {
        public static RouteCollection Routes => RouteTable.Routes;
    }
}
