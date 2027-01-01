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
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore();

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
                    if (!IsSameOriginRequest(context))
                    {
                        context.Response.StatusCode = 403;
                        context.Response.Write(serializer.Serialize(new { success = false, message = "Yêu cầu bị từ chối do không hợp lệ nguồn gốc." }));
                        return;
                    }

                    int variantId;
                    if (!int.TryParse(context.Request.Form["variantId"], out variantId) || variantId <= 0)
                    {
                        context.Response.StatusCode = 400;
                        context.Response.Write(serializer.Serialize(new { success = false, message = "Biến thể không hợp lệ." }));
                        return;
                    }

                    int qty = 1;
                    string rawQty = context.Request.Form["quantity"];
                    if (!string.IsNullOrEmpty(rawQty) && (!int.TryParse(rawQty, out qty) || qty <= 0))
                    {
                        context.Response.StatusCode = 400;
                        context.Response.Write(serializer.Serialize(new { success = false, message = "Số lượng không hợp lệ." }));
                        return;
                    }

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
                        context.Response.StatusCode = 400;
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

                context.Response.StatusCode = 400;
                context.Response.Write(serializer.Serialize(new { success = false, message = "Hành động không được hỗ trợ." }));
            }
            catch (Exception)
            {
                context.Response.StatusCode = 500;
                context.Response.Write(serializer.Serialize(new { success = false, message = "Lỗi máy chủ khi xử lý giỏ hàng." }));
            }
        }

        private static bool IsSameOriginRequest(HttpContext context)
        {
            string secFetchSite = context.Request.Headers["Sec-Fetch-Site"];
            if (!string.IsNullOrEmpty(secFetchSite))
            {
                if (!string.Equals(secFetchSite, "same-origin", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(secFetchSite, "none", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            Uri reqUrl = context.Request.Url;
            string origin = context.Request.Headers["Origin"];
            if (!string.IsNullOrEmpty(origin))
            {
                if (string.Equals(origin, "null", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
                Uri originUri;
                return Uri.TryCreate(origin, UriKind.Absolute, out originUri)
                    && string.Equals(originUri.Scheme, reqUrl.Scheme, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(originUri.Authority, reqUrl.Authority, StringComparison.OrdinalIgnoreCase);
            }

            string referer = context.Request.Headers["Referer"];
            if (!string.IsNullOrEmpty(referer))
            {
                Uri refUri;
                return Uri.TryCreate(referer, UriKind.Absolute, out refUri)
                    && string.Equals(refUri.Scheme, reqUrl.Scheme, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(refUri.Authority, reqUrl.Authority, StringComparison.OrdinalIgnoreCase);
            }

            return false;
        }

        public bool IsReusable => false;
    }
}