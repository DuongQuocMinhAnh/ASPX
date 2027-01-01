using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using BaocaoASPX.Controllers.Helpers;
using BaocaoASPX.Models;
using BaocaoASPX.Models.ViewModels;

namespace BaocaoASPX.Controllers
{
    public class AdminOrderRowDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public string TaxCode { get; set; }
        public string ItemsText { get; set; }
        public decimal GrandTotal { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public string OrderStatus { get; set; }
        public bool RequireVatInvoice { get; set; }
        public string InvoiceNo { get; set; }
    }

    public class AdminUserRowDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public int DeliveredCount { get; set; }
        public int CancelledCount { get; set; }
        public int? DeliveryRate { get; set; }
        public int? CancelRate { get; set; }
        public decimal TotalSpent { get; set; }
    }

    public class AdminService : IDisposable
    {
        private const int MaxImageBytes = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private static readonly Regex HexRegex = new Regex(@"^#[0-9A-Fa-f]{6}$", RegexOptions.Compiled);

        private readonly SageTechDbContext _db = new SageTechDbContext();

        // ==================== DASHBOARD ====================

        public DashboardViewModel BuildDashboard(string periodType = "month", int? year = null, int? month = null, int? quarter = null)
        {
            DateTime anchorDate = _db.Orders
                .AsNoTracking()
                .Where(o => o.OrderStatus == "Hoàn tất")
                .Select(o => (DateTime?)o.CreatedAt)
                .Max()
                ?? _db.Orders.AsNoTracking().Select(o => (DateTime?)o.CreatedAt).Max()
                ?? DateTime.Now;

            string normPeriod = (periodType ?? "month").Trim().ToLowerInvariant();
            if (normPeriod != "quarter" && normPeriod != "year") normPeriod = "month";

            int selYear = year.HasValue ? Clamp(year.Value, 2000, 2100) : anchorDate.Year;
            int selMonth = month.HasValue ? Clamp(month.Value, 1, 12) : anchorDate.Month;
            int selQuarter = quarter.HasValue ? Clamp(quarter.Value, 1, 4) : ((anchorDate.Month - 1) / 3) + 1;

            var availableYears = _db.Orders
                .AsNoTracking()
                .Select(o => o.CreatedAt.Year)
                .Distinct()
                .ToList();

            if (!availableYears.Contains(DateTime.Now.Year)) availableYears.Add(DateTime.Now.Year);
            if (!availableYears.Contains(selYear)) availableYears.Add(selYear);
            availableYears = availableYears.OrderByDescending(y => y).ToList();

            DateTime startDate;
            DateTime endDate;
            string label;
            string chartUnit;

            if (normPeriod == "year")
            {
                startDate = new DateTime(selYear, 1, 1);
                endDate = startDate.AddYears(1);
                label = "Năm " + selYear;
                chartUnit = "Theo quý";
            }
            else if (normPeriod == "quarter")
            {
                int sm = (selQuarter - 1) * 3 + 1;
                startDate = new DateTime(selYear, sm, 1);
                endDate = startDate.AddMonths(3);
                label = string.Format("Quý {0}/{1}", selQuarter, selYear);
                chartUnit = "Theo tháng";
            }
            else
            {
                startDate = new DateTime(selYear, selMonth, 1);
                endDate = startDate.AddMonths(1);
                label = string.Format("Tháng {0:00}/{1}", selMonth, selYear);
                chartUnit = "Theo tuần";
            }

            var orders = _db.Orders
                .AsNoTracking()
                .Include(o => o.OrderDetails)
                .Where(o => o.CreatedAt >= startDate && o.CreatedAt < endDate && o.OrderStatus == "Hoàn tất")
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            decimal totalGross = 0m;
            decimal totalNet = 0m;
            decimal totalVat = 0m;
            decimal totalDiscount = 0m;
            decimal vat10 = 0m;
            decimal vat8 = 0m;
            decimal totalCogs = 0m;
            int invReq = 0;
            int invIssued = 0;
            var ledger = new List<DashboardLedgerRow>();

            foreach (var o in orders)
            {
                decimal ordNet = 0m;
                decimal ordVat = 0m;
                decimal ordCogs = 0m;
                var rateSet = new List<string>();

                foreach (var d in o.OrderDetails)
                {
                    var br = VatHelper.TachVatNguoc(d.UnitPriceInclVatAtSale * d.Quantity, d.CostPriceAtSale * d.Quantity, d.VatRateAtSale / 100m);
                    ordNet += br.DoanhThuTruocThue;
                    ordVat += br.TienVat;
                    ordCogs += br.GiaVon;

                    if (d.VatRateAtSale == 10m) vat10 += br.TienVat;
                    else if (d.VatRateAtSale == 8m) vat8 += br.TienVat;

                    string rLbl = d.VatRateAtSale.ToString("0.##", CultureInfo.InvariantCulture) + "%";
                    if (!rateSet.Contains(rLbl)) rateSet.Add(rLbl);
                }

                decimal ordGross = ordNet + ordVat - o.DiscountAmount;
                decimal ordProfit = ordNet - o.DiscountAmount - ordCogs;

                totalGross += ordGross;
                totalNet += ordNet;
                totalVat += ordVat;
                totalDiscount += o.DiscountAmount;
                totalCogs += ordCogs;

                bool invPending = o.RequireVatInvoice && string.IsNullOrWhiteSpace(o.InvoiceNo);
                if (o.RequireVatInvoice)
                {
                    invReq++;
                    if (!invPending) invIssued++;
                }

                ledger.Add(new DashboardLedgerRow
                {
                    OrderId = o.OrderId,
                    OrderCode = o.OrderCode,
                    CreatedAt = o.CreatedAt,
                    CustomerName = o.CustomerName,
                    TaxCodeDisplay = !string.IsNullOrWhiteSpace(o.TaxCode) ? "MST: " + o.TaxCode : "Khách lẻ",
                    GrandTotal = ordGross,
                    NetRevenue = ordNet,
                    VatAmount = ordVat,
                    VatRateLabel = rateSet.Count > 0 ? string.Join(" + ", rateSet) : "—",
                    Cogs = ordCogs,
                    GrossProfit = ordProfit,
                    PaymentMethod = o.PaymentMethod,
                    OrderStatus = o.OrderStatus,
                    RequireVatInvoice = o.RequireVatInvoice,
                    InvoiceNo = o.InvoiceNo,
                    InvoiceBadgeText = !o.RequireVatInvoice ? "Bán lẻ" : (invPending ? "Chờ xuất HĐ" : o.InvoiceNo),
                    InvoicePending = invPending
                });
            }

            var chartPoints = BuildChartPoints(normPeriod, selQuarter, ledger);

            decimal totalProfit = totalNet - totalDiscount - totalCogs;
            decimal netAfterDiscount = totalNet - totalDiscount;
            decimal margin = netAfterDiscount > 0m ? Math.Round(totalProfit * 100m / netAfterDiscount, 1, MidpointRounding.AwayFromZero) : 0m;
            int vat10Pct = totalVat > 0m ? (int)Math.Round(vat10 * 100m / totalVat, 0, MidpointRounding.AwayFromZero) : 0;
            int vat8Pct = totalVat > 0m
                ? (vat10 + vat8 == totalVat
                    ? 100 - vat10Pct
                    : (int)Math.Round(vat8 * 100m / totalVat, 0, MidpointRounding.AwayFromZero))
                : 0;
            int invPct = invReq > 0 ? (int)Math.Round(invIssued * 100m / invReq, 0, MidpointRounding.AwayFromZero) : 0;

            decimal inventoryValue = _db.ProductVariants
                .AsNoTracking()
                .Where(v => v.IsActive && v.Products.IsActive)
                .Select(v => (decimal?)(v.StockQty * v.CostPrice))
                .Sum() ?? 0m;

            decimal codPending = _db.Orders
                .AsNoTracking()
                .Where(o => o.PaymentMethod == "COD" && o.OrderStatus != "Đã hủy" && o.PaymentStatus != "Đã thanh toán")
                .Select(o => (decimal?)o.GrandTotal)
                .Sum() ?? 0m;

            return new DashboardViewModel
            {
                Period = normPeriod,
                PeriodTitle = label,
                PeriodDescription = string.Format("Kỳ thống kê: {0} · Chỉ tính đơn Hoàn tất (Giá đã gồm VAT)", label),
                ChartUnitLabel = chartUnit,
                SelectedYear = selYear,
                SelectedMonth = selMonth,
                SelectedQuarter = selQuarter,
                AvailableYears = availableYears,
                CompletedOrderCount = ledger.Count,
                GrossTotal = totalGross,
                NetRevenue = totalNet,
                TotalVat = totalVat,
                TotalDiscount = totalDiscount,
                Vat10Amount = vat10,
                Vat8Amount = vat8,
                TotalCogs = totalCogs,
                GrossProfit = totalProfit,
                GrossMarginPercent = margin,
                Vat10Percent = vat10Pct,
                Vat8Percent = vat8Pct,
                InvoiceIssuedPercent = invPct,
                InvoiceIssuedCount = invIssued,
                InvoiceRequiredCount = invReq,
                InventoryValue = inventoryValue,
                CodPendingAmount = codPending,
                ChartPoints = chartPoints,
                LedgerRows = ledger
            };
        }

        private static List<DashboardChartPoint> BuildChartPoints(string normPeriod, int selQuarter, List<DashboardLedgerRow> ledger)
        {
            var raw = new List<DashboardChartPoint>();
            if (normPeriod == "month")
            {
                var groups = ledger.GroupBy(r => Math.Min(4, ((r.CreatedAt.Day - 1) / 7) + 1)).ToDictionary(g => g.Key, g => g.ToList());
                for (int w = 1; w <= 4; w++)
                {
                    List<DashboardLedgerRow> b;
                    groups.TryGetValue(w, out b);
                    raw.Add(new DashboardChartPoint
                    {
                        Label = "Tuần " + w,
                        NetRevenue = b != null ? b.Sum(x => x.NetRevenue) : 0m,
                        GrossProfit = b != null ? b.Sum(x => x.GrossProfit) : 0m
                    });
                }
            }
            else if (normPeriod == "quarter")
            {
                int sm = (selQuarter - 1) * 3 + 1;
                var groups = ledger.GroupBy(r => r.CreatedAt.Month).ToDictionary(g => g.Key, g => g.ToList());
                for (int m = sm; m < sm + 3; m++)
                {
                    List<DashboardLedgerRow> b;
                    groups.TryGetValue(m, out b);
                    raw.Add(new DashboardChartPoint
                    {
                        Label = string.Format("T{0:00}", m),
                        NetRevenue = b != null ? b.Sum(x => x.NetRevenue) : 0m,
                        GrossProfit = b != null ? b.Sum(x => x.GrossProfit) : 0m
                    });
                }
            }
            else
            {
                var groups = ledger.GroupBy(r => ((r.CreatedAt.Month - 1) / 3) + 1).ToDictionary(g => g.Key, g => g.ToList());
                for (int q = 1; q <= 4; q++)
                {
                    List<DashboardLedgerRow> b;
                    groups.TryGetValue(q, out b);
                    raw.Add(new DashboardChartPoint
                    {
                        Label = "Q" + q,
                        NetRevenue = b != null ? b.Sum(x => x.NetRevenue) : 0m,
                        GrossProfit = b != null ? b.Sum(x => x.GrossProfit) : 0m
                    });
                }
            }

            decimal maxVal = raw.SelectMany(x => new[] { x.NetRevenue, x.GrossProfit }).DefaultIfEmpty(0m).Max();
            foreach (var pt in raw)
            {
                pt.RevenueHeightPercent = maxVal > 0m && pt.NetRevenue > 0m ? Math.Max(4, (int)Math.Round(pt.NetRevenue * 100m / maxVal, 0, MidpointRounding.AwayFromZero)) : 0;
                pt.ProfitHeightPercent = maxVal > 0m && pt.GrossProfit > 0m ? Math.Max(4, (int)Math.Round(pt.GrossProfit * 100m / maxVal, 0, MidpointRounding.AwayFromZero)) : 0;
            }
            return raw;
        }

        public byte[] ExportDashboardCsv(string periodType, int? year = null, int? month = null, int? quarter = null)
        {
            var vm = BuildDashboard(periodType, year, month, quarter);
            var sb = new StringBuilder();
            sb.AppendLine("Mã đơn,Ngày tạo,Khách hàng,MST,Tổng thu (Gồm VAT),DT chưa VAT,Tiền VAT,Thuế suất,Giá vốn,Lợi nhuận gộp,PTTT,HĐĐT");
            foreach (var r in vm.LedgerRows)
            {
                sb.AppendLine(string.Join(",",
                    CsvCell(r.OrderCode),
                    CsvCell(r.CreatedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)),
                    CsvCell(r.CustomerName),
                    CsvCell(r.TaxCodeDisplay),
                    r.GrandTotal.ToString("0", CultureInfo.InvariantCulture),
                    r.NetRevenue.ToString("0", CultureInfo.InvariantCulture),
                    r.VatAmount.ToString("0", CultureInfo.InvariantCulture),
                    CsvCell(r.VatRateLabel),
                    r.Cogs.ToString("0", CultureInfo.InvariantCulture),
                    r.GrossProfit.ToString("0", CultureInfo.InvariantCulture),
                    CsvCell(r.PaymentMethod),
                    CsvCell(r.InvoiceBadgeText)));
            }
            sb.AppendLine(string.Join(",",
                CsvCell("TỔNG CỘNG (" + vm.PeriodTitle + ")"),
                CsvCell(vm.CompletedOrderCount + " đơn"),
                "", "",
                vm.GrossTotal.ToString("0", CultureInfo.InvariantCulture),
                vm.NetRevenue.ToString("0", CultureInfo.InvariantCulture),
                vm.TotalVat.ToString("0", CultureInfo.InvariantCulture),
                "",
                vm.TotalCogs.ToString("0", CultureInfo.InvariantCulture),
                vm.GrossProfit.ToString("0", CultureInfo.InvariantCulture),
                "", ""));

            var bom = Encoding.UTF8.GetPreamble();
            var data = Encoding.UTF8.GetBytes(sb.ToString());
            var result = new byte[bom.Length + data.Length];
            Buffer.BlockCopy(bom, 0, result, 0, bom.Length);
            Buffer.BlockCopy(data, 0, result, bom.Length, data.Length);
            return result;
        }

        // ==================== PRODUCTS & VARIANTS ====================

        public List<Categories> GetCategories()
        {
            return _db.Categories.AsNoTracking().Where(c => c.IsActive).OrderBy(c => c.CategoryId).ToList();
        }

        public List<Brands> GetBrands()
        {
            return _db.Brands.AsNoTracking().Where(b => b.IsActive).OrderBy(b => b.BrandId).ToList();
        }

        public List<AdminProductVariantRowViewModel> GetProductVariantRows(string category = "ALL", string keyword = null)
        {
            IQueryable<ProductVariants> q = _db.ProductVariants
                .AsNoTracking()
                .Include(v => v.Products)
                .Include(v => v.Products.Brands)
                .Include(v => v.Products.Categories)
                .Where(v => v.IsActive && v.Products.IsActive);

            if (!string.IsNullOrWhiteSpace(category) && !category.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                string catKey = category.Trim().ToLowerInvariant();
                q = q.Where(v => v.Products.Categories.Slug.ToLower() == catKey || v.Products.Categories.Name.ToLower() == catKey);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string key = keyword.Trim().ToLowerInvariant();
                q = q.Where(v =>
                    v.Products.ProductName.ToLower().Contains(key) ||
                    v.SKU.ToLower().Contains(key) ||
                    v.Products.Brands.BrandName.ToLower().Contains(key));
            }

            var list = q.OrderByDescending(v => v.ProductId).ThenByDescending(v => v.VariantId).ToList();
            return list.Select(v =>
            {
                var specs = CatalogService.ParseSpecs(v.Products.SpecsJson);
                Func<string, string> g = k => specs.ContainsKey(k) ? specs[k] : string.Empty;
                return new AdminProductVariantRowViewModel
                {
                    VariantId = v.VariantId,
                    ProductId = v.ProductId,
                    SKU = v.SKU,
                    ProductName = v.Products.ProductName,
                    BrandId = v.Products.BrandId,
                    BrandName = v.Products.Brands != null ? v.Products.Brands.BrandName : string.Empty,
                    CategoryId = v.Products.CategoryId,
                    CategoryName = v.Products.Categories != null ? v.Products.Categories.Name : string.Empty,
                    CategorySlug = v.Products.Categories != null ? v.Products.Categories.Slug : string.Empty,
                    ShortStory = v.Products.ShortStory,
                    WarrantyText = v.Products.WarrantyText,
                    VatRate = v.Products.VatRate,
                    Capacity = v.Capacity,
                    ColorName = v.ColorName,
                    ColorHex = v.ColorHex,
                    TintHex = v.TintHex ?? v.Products.TintHex,
                    CostPrice = v.CostPrice,
                    SalePriceInclVat = v.SalePriceInclVat,
                    StockQty = v.StockQty,
                    ImageUrl = !string.IsNullOrWhiteSpace(v.ImageUrl) ? v.ImageUrl : v.Products.DefaultImageUrl,
                    SpecScreen = g("Màn hình"),
                    SpecChip = g("Chip"),
                    SpecRam = g("RAM"),
                    SpecCamera = g("Camera"),
                    SpecBattery = g("Pin & Sạc"),
                    SpecOs = g("Hệ điều hành"),
                    SpecConnectivity = g("Kết nối")
                };
            }).ToList();
        }

        public ServiceResult SaveProductVariant(
            int adminId,
            int? editVariantId,
            int categoryId,
            int brandId,
            string productName,
            string sku,
            string shortStory,
            string warrantyText,
            decimal vatRate,
            string capacity,
            string colorName,
            string colorHex,
            string tintHex,
            decimal costPrice,
            decimal salePriceInclVat,
            int stockQty,
            string imageUrl,
            HttpPostedFile uploadedFile,
            string mapUploadFolder,
            Dictionary<string, string> specsDict)
        {
            if (adminId <= 0) return ServiceResult.Fail("Phiên đăng nhập quản trị không hợp lệ.");

            productName = (productName ?? string.Empty).Trim();
            sku = (sku ?? string.Empty).Trim().ToUpperInvariant();
            colorName = (colorName ?? string.Empty).Trim();
            colorHex = string.IsNullOrWhiteSpace(colorHex) ? "#8B6B4F" : colorHex.Trim().ToUpperInvariant();
            tintHex = string.IsNullOrWhiteSpace(tintHex) ? "#5E4634" : tintHex.Trim().ToUpperInvariant();

            if (productName.Length < 2 || productName.Length > 200) return ServiceResult.Fail("Tên sản phẩm phải từ 2 đến 200 ký tự.");
            if (string.IsNullOrEmpty(sku) || !Regex.IsMatch(sku, @"^[A-Za-z0-9\-_]+$")) return ServiceResult.Fail("Mã SKU chỉ được chứa chữ, số, dấu - hoặc _.");
            if (string.IsNullOrEmpty(colorName)) return ServiceResult.Fail("Vui lòng nhập tên màu sắc.");
            if (!HexRegex.IsMatch(colorHex) || !HexRegex.IsMatch(tintHex)) return ServiceResult.Fail("Mã màu HEX phải có định dạng #RRGGBB.");
            if (costPrice < 0m) return ServiceResult.Fail("Giá vốn không được âm.");
            if (salePriceInclVat <= 0m) return ServiceResult.Fail("Giá bán gồm VAT phải lớn hơn 0.");
            if (vatRate < 0m || vatRate > 100m) return ServiceResult.Fail("Thuế suất VAT phải từ 0% đến 100%.");
            if (editVariantId.HasValue ? stockQty < 0 : stockQty < 1) return ServiceResult.Fail(editVariantId.HasValue ? "Tồn kho không được âm." : "Số lượng nhập kho phải >= 1.");

            string uploadedPhys = null;
            string finalImg = null;
            if (uploadedFile != null && uploadedFile.ContentLength > 0)
            {
                string err;
                if (!SaveUploadedImage(uploadedFile, mapUploadFolder, out finalImg, out uploadedPhys, out err))
                {
                    return ServiceResult.Fail(err);
                }
            }
            else if (!string.IsNullOrWhiteSpace(imageUrl))
            {
                string u = imageUrl.Trim();
                bool ok = ((u.StartsWith("/") && !u.StartsWith("//") && !u.StartsWith("/\\"))
                    || (u.StartsWith("~/") && !u.StartsWith("~//") && !u.StartsWith("~/\\"))
                    || u.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                    || u.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                    && u.IndexOfAny(new[] { '"', '\'', '<', '>', '\r', '\n' }) < 0;
                if (!ok || u.Length > 500) return ServiceResult.Fail("URL ảnh không hợp lệ (chỉ chấp nhận http://, https://, ~/ hoặc /Content/... và không chứa ký tự đặc biệt).");
                finalImg = u;
            }

            string specsJson = specsDict != null && specsDict.Any(kv => !string.IsNullOrWhiteSpace(kv.Value))
                ? new JavaScriptSerializer().Serialize(specsDict.Where(kv => !string.IsNullOrWhiteSpace(kv.Value)).ToDictionary(kv => kv.Key, kv => kv.Value.Trim()))
                : null;

            using (var tx = _db.Database.BeginTransaction())
            {
                try
                {
                    if (editVariantId.HasValue && editVariantId.Value > 0)
                    {
                        var variant = _db.ProductVariants.Include(v => v.Products).FirstOrDefault(v => v.VariantId == editVariantId.Value && v.IsActive);
                        if (variant == null) { DeleteQuietly(uploadedPhys); return ServiceResult.Fail("Không tìm thấy biến thể cần cập nhật."); }

                        if (_db.ProductVariants.Any(v => v.VariantId != variant.VariantId && v.SKU.ToLower() == sku.ToLower()))
                        { DeleteQuietly(uploadedPhys); return ServiceResult.Fail(string.Format("Mã SKU '{0}' đã thuộc biến thể khác.", sku)); }

                        int oldStock = variant.StockQty;
                        var prod = variant.Products;
                        prod.ProductName = productName;
                        prod.CategoryId = categoryId;
                        prod.BrandId = brandId;
                        prod.ShortStory = string.IsNullOrWhiteSpace(shortStory) ? null : shortStory.Trim();
                        prod.WarrantyText = string.IsNullOrWhiteSpace(warrantyText) ? null : warrantyText.Trim();
                        prod.VatRate = vatRate;
                        prod.TintHex = tintHex;
                        if (specsJson != null) prod.SpecsJson = specsJson;

                        variant.SKU = sku;
                        variant.Capacity = string.IsNullOrWhiteSpace(capacity) ? null : capacity.Trim();
                        variant.ColorName = colorName;
                        variant.ColorHex = colorHex;
                        variant.TintHex = tintHex;
                        variant.CostPrice = costPrice;
                        variant.SalePriceInclVat = salePriceInclVat;
                        variant.StockQty = stockQty;
                        if (finalImg != null) variant.ImageUrl = finalImg;

                        int delta = stockQty - oldStock;
                        if (delta != 0)
                        {
                            _db.InventoryTransactions.Add(new InventoryTransactions
                            {
                                VariantId = variant.VariantId,
                                CreatedByAdminId = adminId,
                                Type = delta > 0 ? "IMPORT" : "ADJUST_OUT",
                                Quantity = Math.Abs(delta),
                                UnitCost = costPrice,
                                ReferenceCode = Truncate("ADJ-" + sku, 60),
                                CreatedAt = DateTime.Now
                            });
                        }

                        WriteAudit(adminId, "ProductVariants", "UPDATE_VARIANT", string.Format("[#{0}] SP: {1} | SKU: {2} | Tồn: {3}->{4}", variant.VariantId, productName, sku, oldStock, stockQty));
                        _db.SaveChanges();
                        tx.Commit();
                        return ServiceResult.Ok(string.Format("Đã cập nhật biến thể SKU '{0}'.", sku));
                    }
                    else
                    {
                        if (_db.ProductVariants.Any(v => v.SKU.ToLower() == sku.ToLower()))
                        { DeleteQuietly(uploadedPhys); return ServiceResult.Fail(string.Format("Mã SKU '{0}' đã tồn tại.", sku)); }

                        var existingProd = _db.Products.FirstOrDefault(p => p.IsActive && p.BrandId == brandId && p.ProductName.ToLower() == productName.ToLower());
                        Products targetProd;
                        bool merged = false;
                        if (existingProd != null)
                        {
                            targetProd = existingProd;
                            merged = true;
                        }
                        else
                        {
                            targetProd = new Products
                            {
                                ProductName = productName,
                                Slug = BuildUniqueSlug(productName),
                                CategoryId = categoryId,
                                BrandId = brandId,
                                ShortStory = string.IsNullOrWhiteSpace(shortStory) ? null : shortStory.Trim(),
                                SpecsJson = specsJson,
                                VatRate = vatRate,
                                WarrantyText = string.IsNullOrWhiteSpace(warrantyText) ? null : warrantyText.Trim(),
                                TintHex = tintHex,
                                DefaultImageUrl = finalImg,
                                IsActive = true
                            };
                            _db.Products.Add(targetProd);
                            _db.SaveChanges();
                        }

                        var nv = new ProductVariants
                        {
                            ProductId = targetProd.ProductId,
                            SKU = sku,
                            Capacity = string.IsNullOrWhiteSpace(capacity) ? null : capacity.Trim(),
                            ColorName = colorName,
                            ColorHex = colorHex,
                            TintHex = tintHex,
                            CostPrice = costPrice,
                            SalePriceInclVat = salePriceInclVat,
                            StockQty = stockQty,
                            ImageUrl = finalImg,
                            IsActive = true
                        };
                        _db.ProductVariants.Add(nv);
                        _db.SaveChanges();

                        _db.InventoryTransactions.Add(new InventoryTransactions
                        {
                            VariantId = nv.VariantId,
                            CreatedByAdminId = adminId,
                            Type = "IMPORT",
                            Quantity = nv.StockQty,
                            UnitCost = nv.CostPrice,
                            ReferenceCode = Truncate("INIT-" + nv.SKU, 60),
                            CreatedAt = DateTime.Now
                        });

                        WriteAudit(adminId, merged ? "ProductVariants" : "Products", merged ? "CREATE_VARIANT" : "CREATE_PRODUCT",
                            string.Format("[#{0}] SP: {1} | SKU: {2} | Giá: {3:N0} | Tồn: {4}", nv.VariantId, targetProd.ProductName, sku, salePriceInclVat, stockQty));

                        _db.SaveChanges();
                        tx.Commit();
                        return ServiceResult.Ok(merged
                            ? string.Format("Đã thêm biến thể SKU '{0}' vào sản phẩm '{1}'.", sku, targetProd.ProductName)
                            : string.Format("Đã tạo sản phẩm mới '{0}' (SKU: {1}).", targetProd.ProductName, sku));
                    }
                }
                catch (DbEntityValidationException ex)
                {
                    tx.Rollback();
                    DeleteQuietly(uploadedPhys);
                    string err = ex.EntityValidationErrors.SelectMany(e => e.ValidationErrors).Select(e => e.ErrorMessage).FirstOrDefault();
                    return ServiceResult.Fail(err ?? "Dữ liệu không hợp lệ.");
                }
                catch (DbUpdateException)
                {
                    tx.Rollback();
                    DeleteQuietly(uploadedPhys);
                    return ServiceResult.Fail("Không thể lưu dữ liệu (SKU hoặc Slug có thể bị trùng).");
                }
                catch (Exception)
                {
                    tx.Rollback();
                    DeleteQuietly(uploadedPhys);
                    return ServiceResult.Fail("Đã xảy ra lỗi khi lưu sản phẩm.");
                }
            }
        }

        public ServiceResult SoftDeleteVariant(int adminId, int variantId)
        {
            if (adminId <= 0) return ServiceResult.Fail("Phiên đăng nhập quản trị không hợp lệ.");

            var variant = _db.ProductVariants.Include(v => v.Products).FirstOrDefault(v => v.VariantId == variantId && v.IsActive);
            if (variant == null) return ServiceResult.Fail("Không tìm thấy biến thể cần xóa.");

            variant.IsActive = false;
            WriteAudit(adminId, "ProductVariants", "SOFT_DELETE_VARIANT", string.Format("Ngừng kinh doanh SKU: {0} ({1})", variant.SKU, variant.Products != null ? variant.Products.ProductName : ""));
            _db.SaveChanges();
            return ServiceResult.Ok(string.Format("Đã ngừng kinh doanh biến thể SKU '{0}'.", variant.SKU));
        }

        // ==================== ORDERS ====================

        public List<AdminOrderRowDto> GetOrders(string field = "ALL", string keyword = null, string sort = "newest", string status = "ALL")
        {
            IQueryable<Orders> q = _db.Orders.AsNoTracking().Include(o => o.OrderDetails);

            if (!string.IsNullOrWhiteSpace(status) && !status.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                string st = status.Trim();
                if (st == "Chờ xác nhận")
                {
                    q = q.Where(o => o.OrderStatus == "Chờ xác nhận" || o.OrderStatus == "Pending");
                }
                else
                {
                    q = q.Where(o => o.OrderStatus == st);
                }
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim().ToLowerInvariant();
                switch ((field ?? "ALL").ToUpperInvariant())
                {
                    case "NAME": q = q.Where(o => o.CustomerName.ToLower().Contains(kw)); break;
                    case "CODE": q = q.Where(o => o.OrderCode.ToLower().Contains(kw)); break;
                    case "PRODUCT": q = q.Where(o => o.OrderDetails.Any(d => d.ProductNameSnapshot.ToLower().Contains(kw) || d.SkuSnapshot.ToLower().Contains(kw))); break;
                    default:
                        q = q.Where(o => o.CustomerName.ToLower().Contains(kw) || o.OrderCode.ToLower().Contains(kw) || o.OrderDetails.Any(d => d.ProductNameSnapshot.ToLower().Contains(kw) || d.SkuSnapshot.ToLower().Contains(kw)));
                        break;
                }
            }

            q = string.Equals(sort, "oldest", StringComparison.OrdinalIgnoreCase)
                ? q.OrderBy(o => o.CreatedAt)
                : q.OrderByDescending(o => o.CreatedAt);

            return q.ToList().Select(o => new AdminOrderRowDto
            {
                OrderId = o.OrderId,
                OrderCode = o.OrderCode,
                CreatedAt = o.CreatedAt,
                CustomerName = o.CustomerName,
                Phone = o.Phone,
                TaxCode = o.TaxCode,
                ItemsText = string.Join(", ", o.OrderDetails.Select(d => d.Quantity + "× " + d.SkuSnapshot)),
                GrandTotal = o.GrandTotal,
                PaymentMethod = o.PaymentMethod,
                PaymentStatus = o.PaymentStatus,
                OrderStatus = o.OrderStatus,
                RequireVatInvoice = o.RequireVatInvoice,
                InvoiceNo = o.InvoiceNo
            }).ToList();
        }

        public ServiceResult UpdateOrderInvoiceNo(int adminId, int orderId, string invoiceNo)
        {
            if (adminId <= 0)
            {
                return ServiceResult.Fail("Phiên đăng nhập quản trị không hợp lệ.");
            }

            string cleanInv = (invoiceNo ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(cleanInv))
            {
                return ServiceResult.Fail("Vui lòng nhập số hóa đơn điện tử (VD: HD-2026-0015).");
            }
            if (cleanInv.Length > 60)
            {
                return ServiceResult.Fail("Số hóa đơn điện tử không được vượt quá 60 ký tự.");
            }
            if (cleanInv.Any(char.IsControl))
            {
                return ServiceResult.Fail("Số hóa đơn điện tử chứa ký tự không hợp lệ.");
            }

            using (var tx = _db.Database.BeginTransaction())
            {
                try
                {
                    var order = _db.Orders.AsNoTracking().FirstOrDefault(o => o.OrderId == orderId);
                    if (order == null)
                    {
                        return ServiceResult.Fail("Không tìm thấy đơn hàng.");
                    }
                    if (order.OrderStatus == "Đã hủy")
                    {
                        return ServiceResult.Fail("Không thể xuất số HĐĐT cho đơn hàng đã hủy.");
                    }
                    if (!order.RequireVatInvoice)
                    {
                        return ServiceResult.Fail("Đơn hàng bán lẻ này không yêu cầu xuất hóa đơn GTGT.");
                    }

                    int updated = _db.Database.ExecuteSqlCommand(
                        "UPDATE Orders SET InvoiceNo = @inv WHERE OrderId = @id AND OrderStatus <> @cancelled",
                        new SqlParameter("@inv", cleanInv),
                        new SqlParameter("@id", orderId),
                        new SqlParameter("@cancelled", "Đã hủy"));

                    if (updated == 0)
                    {
                        tx.Rollback();
                        return ServiceResult.Fail("Không thể cập nhật số HĐĐT cho đơn hàng này.");
                    }

                    string auditDetail = string.IsNullOrWhiteSpace(order.InvoiceNo)
                        ? string.Format("Cấp HĐĐT {0} cho đơn {1}", cleanInv, order.OrderCode)
                        : string.Format("Cập nhật HĐĐT đơn {0}: {1} -> {2}", order.OrderCode, order.InvoiceNo, cleanInv);

                    WriteAudit(adminId, "Orders", "ISSUE_INVOICE", auditDetail);
                    _db.SaveChanges();
                    tx.Commit();
                    return ServiceResult.Ok(string.Format("Đã lưu số HĐĐT '{0}' cho đơn {1}.", cleanInv, order.OrderCode));
                }
                catch (Exception)
                {
                    tx.Rollback();
                    return ServiceResult.Fail("Lỗi khi cập nhật số HĐĐT.");
                }
            }
        }

        public ServiceResult UpdateOrderStatus(int adminId, int orderId, string newStatus, string invoiceNo = null)
        {
            if (adminId <= 0)
            {
                return ServiceResult.Fail("Phiên đăng nhập quản trị không hợp lệ.");
            }

            string cleanInv = null;
            if (!string.IsNullOrWhiteSpace(invoiceNo))
            {
                string trimmedInv = invoiceNo.Trim();
                if (trimmedInv.Length > 60)
                {
                    return ServiceResult.Fail("Số hóa đơn điện tử không được vượt quá 60 ký tự.");
                }
                if (trimmedInv.Any(char.IsControl))
                {
                    return ServiceResult.Fail("Số hóa đơn điện tử chứa ký tự không hợp lệ.");
                }
                cleanInv = trimmedInv;
            }

            using (var tx = _db.Database.BeginTransaction())
            {
                try
                {
                    var order = _db.Orders
                        .AsNoTracking()
                        .Include(o => o.OrderDetails)
                        .FirstOrDefault(o => o.OrderId == orderId);

                    if (order == null)
                    {
                        return ServiceResult.Fail("Không tìm thấy đơn hàng.");
                    }

                    string oldStatus = order.OrderStatus;

                    if (oldStatus == "Hoàn tất" || oldStatus == "Đã hủy")
                    {
                        if (cleanInv != null && oldStatus == "Hoàn tất")
                        {
                            if (!order.RequireVatInvoice)
                            {
                                return ServiceResult.Fail("Đơn hàng bán lẻ này không yêu cầu xuất hóa đơn GTGT.");
                            }

                            int invUpdated = _db.Database.ExecuteSqlCommand(
                                "UPDATE Orders SET InvoiceNo = @inv WHERE OrderId = @id AND OrderStatus = @completed",
                                new SqlParameter("@inv", cleanInv),
                                new SqlParameter("@id", orderId),
                                new SqlParameter("@completed", "Hoàn tất"));

                            if (invUpdated == 0)
                            {
                                tx.Rollback();
                                return ServiceResult.Fail("Không thể cập nhật số HĐĐT cho đơn hàng này.");
                            }

                            string invDetail = string.IsNullOrWhiteSpace(order.InvoiceNo)
                                ? string.Format("Cấp HĐĐT {0} cho đơn {1}", cleanInv, order.OrderCode)
                                : string.Format("Cập nhật HĐĐT đơn {0}: {1} -> {2}", order.OrderCode, order.InvoiceNo, cleanInv);

                            WriteAudit(adminId, "Orders", "ISSUE_INVOICE", invDetail);
                            _db.SaveChanges();
                            tx.Commit();
                            return ServiceResult.Ok(string.Format("Đã cập nhật số HĐĐT {0} cho đơn {1}.", cleanInv, order.OrderCode));
                        }

                        return ServiceResult.Fail("Đơn hàng đã chốt, không thể đổi trạng thái.");
                    }

                    if (newStatus == "Đang giao")
                    {
                        int updated = _db.Database.ExecuteSqlCommand(
                            "UPDATE Orders SET OrderStatus = @shipping WHERE OrderId = @id AND OrderStatus IN (@pending1, @pending2)",
                            new SqlParameter("@shipping", "Đang giao"),
                            new SqlParameter("@id", orderId),
                            new SqlParameter("@pending1", "Chờ xác nhận"),
                            new SqlParameter("@pending2", "Pending"));

                        if (updated == 0)
                        {
                            tx.Rollback();
                            return ServiceResult.Fail("Chỉ có thể duyệt đơn đang ở trạng thái Chờ xác nhận.");
                        }

                        WriteAudit(adminId, "Orders", "APPROVE_ORDER", string.Format("Duyệt đơn {0}: {1} -> Đang giao", order.OrderCode, oldStatus));
                        _db.SaveChanges();
                        tx.Commit();
                        return ServiceResult.Ok(string.Format("Đã cập nhật đơn {0} sang trạng thái 'Đang giao'.", order.OrderCode));
                    }

                    if (newStatus == "Hoàn tất")
                    {
                        if (cleanInv != null && !order.RequireVatInvoice)
                        {
                            return ServiceResult.Fail("Đơn hàng bán lẻ này không yêu cầu xuất hóa đơn GTGT.");
                        }

                        int updated = cleanInv != null
                            ? _db.Database.ExecuteSqlCommand(
                                "UPDATE Orders SET OrderStatus = @completed, PaymentStatus = @paid, InvoiceNo = @inv WHERE OrderId = @id AND OrderStatus IN (@pending1, @pending2, @shipping)",
                                new SqlParameter("@completed", "Hoàn tất"),
                                new SqlParameter("@paid", "Đã thanh toán"),
                                new SqlParameter("@inv", cleanInv),
                                new SqlParameter("@id", orderId),
                                new SqlParameter("@pending1", "Chờ xác nhận"),
                                new SqlParameter("@pending2", "Pending"),
                                new SqlParameter("@shipping", "Đang giao"))
                            : _db.Database.ExecuteSqlCommand(
                                "UPDATE Orders SET OrderStatus = @completed, PaymentStatus = @paid WHERE OrderId = @id AND OrderStatus IN (@pending1, @pending2, @shipping)",
                                new SqlParameter("@completed", "Hoàn tất"),
                                new SqlParameter("@paid", "Đã thanh toán"),
                                new SqlParameter("@id", orderId),
                                new SqlParameter("@pending1", "Chờ xác nhận"),
                                new SqlParameter("@pending2", "Pending"),
                                new SqlParameter("@shipping", "Đang giao"));

                        if (updated == 0)
                        {
                            tx.Rollback();
                            return ServiceResult.Fail("Đơn hàng không ở trạng thái có thể hoàn tất.");
                        }

                        string detail = cleanInv != null
                            ? string.Format("Hoàn tất đơn {0}: {1} -> Hoàn tất | HĐĐT: {2}", order.OrderCode, oldStatus, cleanInv)
                            : string.Format("Hoàn tất đơn {0}: {1} -> Hoàn tất", order.OrderCode, oldStatus);
                        WriteAudit(adminId, "Orders", "COMPLETE_ORDER", detail);
                        _db.SaveChanges();
                        tx.Commit();
                        return ServiceResult.Ok(cleanInv != null
                            ? string.Format("Đã hoàn tất đơn {0} và lưu số HĐĐT '{1}'.", order.OrderCode, cleanInv)
                            : string.Format("Đã cập nhật đơn {0} sang trạng thái 'Hoàn tất'.", order.OrderCode));
                    }

                    if (newStatus == "Đã hủy")
                    {
                        int updated = _db.Database.ExecuteSqlCommand(
                            "UPDATE Orders SET OrderStatus = @cancelled WHERE OrderId = @id AND OrderStatus NOT IN (@completed, @cancelled)",
                            new SqlParameter("@cancelled", "Đã hủy"),
                            new SqlParameter("@id", orderId),
                            new SqlParameter("@completed", "Hoàn tất"));

                        if (updated == 0)
                        {
                            tx.Rollback();
                            return ServiceResult.Fail("Đơn hàng đã được chốt hoặc hủy trước đó.");
                        }

                        foreach (var d in order.OrderDetails)
                        {
                            int restocked = _db.Database.ExecuteSqlCommand(
                                "UPDATE ProductVariants SET StockQty = StockQty + @qty WHERE VariantId = @vid",
                                new SqlParameter("@qty", d.Quantity),
                                new SqlParameter("@vid", d.VariantId));

                            if (restocked > 0)
                            {
                                _db.InventoryTransactions.Add(new InventoryTransactions
                                {
                                    VariantId = d.VariantId,
                                    CreatedByAdminId = adminId,
                                    Type = "RETURN",
                                    Quantity = d.Quantity,
                                    UnitCost = d.CostPriceAtSale,
                                    ReferenceCode = order.OrderCode,
                                    CreatedAt = DateTime.Now
                                });
                            }
                        }

                        WriteAudit(adminId, "Orders", "CANCEL_ORDER", string.Format("Hủy đơn {0} và hoàn kho ({1} dòng SKU)", order.OrderCode, order.OrderDetails.Count));
                        _db.SaveChanges();
                        tx.Commit();
                        return ServiceResult.Ok(string.Format("Đã hủy đơn {0} và hoàn trả tồn kho.", order.OrderCode));
                    }

                    return ServiceResult.Fail("Trạng thái cập nhật không hợp lệ.");
                }
                catch (Exception)
                {
                    tx.Rollback();
                    return ServiceResult.Fail("Lỗi khi cập nhật trạng thái đơn hàng.");
                }
            }
        }

        // ==================== USERS ====================

        public List<AdminUserRowDto> GetUsers(string keyword = null)
        {
            IQueryable<Users> q = _db.Users.AsNoTracking().Include(u => u.Orders).Where(u => !u.IsDeleted);
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim().ToLowerInvariant();
                q = q.Where(u => u.FullName.ToLower().Contains(kw) || u.Email.ToLower().Contains(kw) || (u.Phone != null && u.Phone.Contains(kw)));
            }

            return q.OrderBy(u => u.UserId).ToList().Select(u =>
            {
                int delivered = u.Orders.Count(o => o.OrderStatus == "Hoàn tất");
                int cancelled = u.Orders.Count(o => o.OrderStatus == "Đã hủy");
                int total = delivered + cancelled;
                decimal spent = u.Orders.Where(o => o.OrderStatus == "Hoàn tất").Sum(o => (decimal?)o.GrandTotal) ?? 0m;
                return new AdminUserRowDto
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Email = u.Email,
                    Phone = u.Phone,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    DeliveredCount = delivered,
                    CancelledCount = cancelled,
                    DeliveryRate = total > 0 ? (int?)Math.Round(delivered * 100.0 / total, 0, MidpointRounding.AwayFromZero) : null,
                    CancelRate = total > 0 ? (int?)Math.Round(cancelled * 100.0 / total, 0, MidpointRounding.AwayFromZero) : null,
                    TotalSpent = spent
                };
            }).ToList();
        }

        public ServiceResult ToggleLockUser(int adminId, int targetUserId)
        {
            if (adminId <= 0) return ServiceResult.Fail("Phiên đăng nhập quản trị không hợp lệ.");
            if (targetUserId == adminId) return ServiceResult.Fail("Không thể tự khóa chính tài khoản đang đăng nhập.");

            var user = _db.Users.FirstOrDefault(u => u.UserId == targetUserId && !u.IsDeleted);
            if (user == null) return ServiceResult.Fail("Không tìm thấy tài khoản.");
            if (AuthHelper.IsAdminRole(user.Role)) return ServiceResult.Fail("Không thể khóa tài khoản Super Admin / Admin!");

            user.IsActive = !user.IsActive;
            WriteAudit(adminId, "Users", user.IsActive ? "UNLOCK_USER" : "LOCK_USER", string.Format("{0} tài khoản {1}", user.IsActive ? "Mở khóa" : "Khóa", user.Email));
            _db.SaveChanges();
            return ServiceResult.Ok(string.Format("Đã {0} tài khoản {1}.", user.IsActive ? "mở khóa" : "khóa", user.Email));
        }

        public ServiceResult SoftDeleteUser(int adminId, int targetUserId)
        {
            if (adminId <= 0) return ServiceResult.Fail("Phiên đăng nhập quản trị không hợp lệ.");
            if (targetUserId == adminId) return ServiceResult.Fail("Không thể tự xóa chính tài khoản đang đăng nhập.");

            var user = _db.Users.FirstOrDefault(u => u.UserId == targetUserId && !u.IsDeleted);
            if (user == null) return ServiceResult.Fail("Không tìm thấy tài khoản.");
            if (AuthHelper.IsAdminRole(user.Role)) return ServiceResult.Fail("Không thể xóa tài khoản Super Admin / Admin!");

            user.IsDeleted = true;
            user.IsActive = false;
            user.DeletedAt = DateTime.Now;
            WriteAudit(adminId, "Users", "SOFT_DELETE_USER", string.Format("Xóa mềm (IsDeleted = true) tài khoản {0}", user.Email));
            _db.SaveChanges();
            return ServiceResult.Ok(string.Format("Đã xóa mềm tài khoản {0} (bảo toàn lịch sử đơn hàng & báo cáo).", user.Email));
        }

        // ==================== AUDIT LOGS & INVENTORY ====================

        public List<AuditLogs> GetAuditLogs(int take = 200, string module = null, string keyword = null)
        {
            int limit = Clamp(take, 1, 500);
            IQueryable<AuditLogs> q = _db.AuditLogs.AsNoTracking().Include(a => a.Users);

            if (!string.IsNullOrWhiteSpace(module) && !module.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                string mod = module.Trim();
                q = q.Where(a => a.Module == mod);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim().ToLowerInvariant();
                q = q.Where(a =>
                    a.Action.ToLower().Contains(kw) ||
                    (a.Detail != null && a.Detail.ToLower().Contains(kw)) ||
                    (a.Users != null && a.Users.FullName.ToLower().Contains(kw)));
            }

            return q.OrderByDescending(a => a.CreatedAt).Take(limit).ToList();
        }

        public List<InventoryTransactions> GetInventoryTransactions(int take = 200, string type = null, string keyword = null)
        {
            int limit = Clamp(take, 1, 500);
            IQueryable<InventoryTransactions> q = _db.InventoryTransactions
                .AsNoTracking()
                .Include(i => i.ProductVariants)
                .Include(i => i.Users);

            if (!string.IsNullOrWhiteSpace(type) && !type.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                string t = type.Trim().ToUpperInvariant();
                q = q.Where(i => i.Type == t);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim().ToLowerInvariant();
                q = q.Where(i =>
                    (i.ReferenceCode != null && i.ReferenceCode.ToLower().Contains(kw)) ||
                    (i.ProductVariants != null && i.ProductVariants.SKU.ToLower().Contains(kw)) ||
                    (i.Users != null && i.Users.FullName.ToLower().Contains(kw)));
            }

            return q.OrderByDescending(i => i.CreatedAt).Take(limit).ToList();
        }

        // ==================== HELPERS ====================

        private void WriteAudit(int adminId, string module, string action, string detail)
        {
            _db.AuditLogs.Add(new AuditLogs
            {
                AdminUserId = adminId,
                Module = Truncate(module, 60),
                Action = Truncate(action, 100),
                Detail = Truncate(detail, 1000),
                CreatedAt = DateTime.Now
            });
        }

        private string BuildUniqueSlug(string name)
        {
            string baseSlug = GenerateSlug(name);
            string cand = baseSlug;
            int idx = 2;
            while (_db.Products.Any(p => p.Slug == cand))
            {
                string tail = "-" + idx++;
                cand = (baseSlug.Length > 220 - tail.Length ? baseSlug.Substring(0, 220 - tail.Length) : baseSlug) + tail;
            }
            return cand;
        }

        private static string GenerateSlug(string text)
        {
            string r = (text ?? "san-pham").Trim().Replace('đ', 'd').Replace('Đ', 'd').Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in r) if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            string slug = Regex.Replace(sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant(), @"[^a-z0-9]+", "-").Trim('-');
            return Truncate(string.IsNullOrEmpty(slug) ? "san-pham" : slug, 200);
        }

        private static bool SaveUploadedImage(HttpPostedFile file, string folderPath, out string virtualPath, out string physicalPath, out string error)
        {
            virtualPath = null; physicalPath = null; error = null;
            if (file.ContentLength > MaxImageBytes) { error = "Dung lượng ảnh không được vượt quá 5 MB."; return false; }
            string ext = (Path.GetExtension(file.FileName) ?? string.Empty).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext)) { error = "Chỉ hỗ trợ ảnh JPG, JPEG, PNG hoặc WEBP."; return false; }

            byte[] hdr = new byte[12];
            long pos = file.InputStream.Position;
            file.InputStream.Position = 0;
            int read = file.InputStream.Read(hdr, 0, hdr.Length);
            file.InputStream.Position = pos;

            bool valid = (ext == ".jpg" || ext == ".jpeg") ? (read >= 3 && hdr[0] == 0xFF && hdr[1] == 0xD8 && hdr[2] == 0xFF)
                : ext == ".png" ? (read >= 8 && hdr[0] == 0x89 && hdr[1] == 0x50 && hdr[2] == 0x4E && hdr[3] == 0x47)
                : (read >= 12 && hdr[0] == 'R' && hdr[1] == 'I' && hdr[2] == 'F' && hdr[3] == 'F' && hdr[8] == 'W' && hdr[9] == 'E' && hdr[10] == 'B' && hdr[11] == 'P');

            if (!valid) { error = "Nội dung tệp không phải ảnh JPG/PNG/WEBP hợp lệ."; return false; }

            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);
            string fileName = Guid.NewGuid().ToString("N") + ext;
            physicalPath = Path.Combine(folderPath, fileName);
            file.SaveAs(physicalPath);
            virtualPath = "/Content/images/products/" + fileName;
            return true;
        }

        private static void DeleteQuietly(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            try { if (File.Exists(path)) File.Delete(path); } catch (Exception) { }
        }

        private static string CsvCell(string val)
        {
            string s = val ?? string.Empty;
            if (s.Length > 0 && (s[0] == '=' || s[0] == '+' || s[0] == '-' || s[0] == '@' || s[0] == '\t' || s[0] == '\r')) s = "'" + s;
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }

        private static int Clamp(int v, int min, int max) => v < min ? min : (v > max ? max : v);
        private static string Truncate(string s, int max) => string.IsNullOrEmpty(s) ? s : (s.Length <= max ? s : s.Substring(0, max));

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}