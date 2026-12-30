using System;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;
using BaocaoASPX.Controllers;

namespace BaocaoASPX.Handlers
{
    public class CartHandler : IHttpHandler, IRequiresSessionState
    {
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json; charset=utf-8";
            var serializer = new JavaScriptSerializer();
            string action = (context.Request["action"] ?? string.Empty).Trim().ToLowerInvariant();

            try
            {
                if (action == "count")
                {
                    var cart = CartService.GetSessionCart(context.Session);
                    int count = 0;
                    foreach (var item in cart) count += item.Quantity;
                    context.Response.Write(serializer.Serialize(new { success = true, cartCount = count }));
                    return;
                }

                if (action == "add" && context.Request.HttpMethod == "POST")
                {
                    int variantId;
                    int qty = 1;
                    if (!int.TryParse(context.Request.Form["variantId"], out variantId) || variantId <= 0)
                    {
                        context.Response.Write(serializer.Serialize(new { success = false, message = "Biến thể không hợp lệ." }));
                        return;
                    }
                    int.TryParse(context.Request.Form["quantity"], out qty);
                    if (qty <= 0) qty = 1;

                    using (var svc = new CartService())
                    {
                        var res = svc.AddToCart(context.Session, variantId, qty);
                        int count = context.Session["CartCount"] != null ? Convert.ToInt32(context.Session["CartCount"]) : 0;
                        context.Response.Write(serializer.Serialize(new { success = res.Success, message = res.Message, cartCount = count }));
                    }
                    return;
                }

                if (action == "variant")
                {
                    int productId;
                    if (!int.TryParse(context.Request["productId"], out productId) || productId <= 0)
                    {
                        context.Response.Write(serializer.Serialize(new { success = false, message = "Mã sản phẩm không hợp lệ." }));
                        return;
                    }
                    using (var cat = new CatalogService())
                    {
                        var dto = cat.GetVariantDto(productId, context.Request["capacity"], context.Request["color"]);
                        context.Response.Write(serializer.Serialize(dto != null
                            ? (object)new { success = true, data = dto }
                            : new { success = false, message = "Không tìm thấy biến thể phù hợp." }));
                    }
                    return;
                }

                context.Response.Write(serializer.Serialize(new { success = false, message = "Hành động không được hỗ trợ." }));
            }
            catch (Exception)
            {
                context.Response.StatusCode = 500;
                context.Response.Write(serializer.Serialize(new { success = false, message = "Lỗi máy chủ khi xử lý giỏ hàng." }));
            }
        }

        public bool IsReusable => false;
    }
}
