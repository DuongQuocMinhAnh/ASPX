using System;
using System.Data.Entity;
using System.Web;
using BaocaoASPX.Models;

namespace BaocaoASPX
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // EF Code First: tự tạo database SageTechDB và seed dữ liệu mẫu nếu chưa tồn tại
            Database.SetInitializer(new SageTechDbInitializer());
        }
    }
}
