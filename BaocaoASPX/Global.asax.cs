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

            // Sử dụng database SageTechDB đã được khởi tạo sẵn trên .\SQLEXPRESS
            Database.SetInitializer<SageTech>(null);
        }
    }

    internal static class RouteRegistrationHelper
    {
        public static RouteCollection Routes => RouteTable.Routes;
    }
}
