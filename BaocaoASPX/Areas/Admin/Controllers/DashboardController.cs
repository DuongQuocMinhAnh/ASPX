using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using BaocaoASPX.Controllers.Helpers;
using BaocaoASPX.Models;
using BaocaoASPX.Models.ViewModels;

namespace BaocaoASPX.Areas.Admin.Controllers
{
    public class DashboardSeriesPoint
    {
        public string Label { get; set; }
        public int OrderCount { get; set; }
        public decimal RevenueBeforeVat { get; set; }
        public decimal VatAmount { get; set; }
        public decimal CostTotal { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal GrandTotal { get; set; }
    }

    public class DashboardTopProduct
    {
        public string SKU { get; set; }
        public string ProductName { get; set; }
        public int TotalQty { get; set; }
        public decimal RevenueBeforeVat { get; set; }
        public decimal GrossProfit { get; set; }
    }

    public class DashboardOrderRow
    {
        public Orders Order { get; set; }
        public decimal RevenueBeforeVat { get; set; }
        public decimal VatAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal CostTotal { get; set; }
        public decimal GrossProfit { get; set; }
        public bool IsPending { get; set; }
    }

    public class DashboardReport
    {
        public string PeriodType { get; set; }
        public string PeriodLabel { get; set; }
        public string ChartUnit { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Quarter { get; set; }

        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int CancelledOrders { get; set; }

        public decimal TotalRevenueBeforeVat { get; set; }
        public decimal TotalVat { get; set; }
        public decimal TotalVat10 { get; set; }
        public decimal TotalVat8 { get; set; }
        public decimal Vat10Percent { get; set; }
        public decimal Vat8Percent { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalGrandTotal { get; set; }
        public decimal TotalCost { get; set; }
        public decimal TotalGrossProfit { get; set; }
        public decimal GrossMarginPercent { get; set; }

        public int EInvoiceRequestedCount { get; set; }
        public int EInvoiceIssuedCount { get; set; }
        public decimal EInvoicePercent { get; set; }

        public List<DashboardOrderRow> OrderRows { get; set; }
        public List<DashboardSeriesPoint> Series { get; set; }
        public List<DashboardTopProduct> TopProducts { get; set; }
    }

    [AdminAuthorize]
    public class DashboardController : Controller
    {
        private readonly SageTechDbContext _db = new SageTechDbContext();

        // GET: /Admin/Dashboard
        public ActionResult Index(string periodType = "month", int? year = null, int? month = null, int? quarter = null)
        {
            var report = BuildReport(periodType, year, month, quarter);

            var availableYears = _db.Orders
                .AsNoTracking()
                .Select(o => o.CreatedAt.Year)
                .Distinct()
                .ToList();

            int currentYear = DateTime.Now.Year;
            if (!availableYears.Contains(currentYear))
            {
                availableYears.Add(currentYear);
            }
            if (!availableYears.Contains(report.Year))
            {
                availableYears.Add(report.Year);
            }
            availableYears = availableYears.OrderByDescending(y => y).ToList();

            // Giữ tương thích với ViewBag.TongDoanhThu đang có sẵn trong Areas/Admin/Views/Dashboard/Index.cshtml
            ViewBag.TongDoanhThu = report.TotalGrandTotal;

            ViewBag.PeriodType = report.PeriodType;
            ViewBag.PeriodLabel = report.PeriodLabel;
            ViewBag.ChartUnit = report.ChartUnit;
            ViewBag.SelectedYear = report.Year;
            ViewBag.SelectedMonth = report.Month;
            ViewBag.SelectedQuarter = report.Quarter;
            ViewBag.AvailableYears = availableYears;

            ViewBag.TotalOrders = report.TotalOrders;
            ViewBag.PendingOrders = report.PendingOrders;
            ViewBag.CancelledOrders = report.CancelledOrders;
            ViewBag.TotalRevenueBeforeVat = report.TotalRevenueBeforeVat;
            ViewBag.TotalVat = report.TotalVat;
            ViewBag.TotalVat10 = report.TotalVat10;
            ViewBag.TotalVat8 = report.TotalVat8;
            ViewBag.Vat10Percent = report.Vat10Percent;
            ViewBag.Vat8Percent = report.Vat8Percent;
            ViewBag.TotalDiscount = report.TotalDiscount;
            ViewBag.TotalGrandTotal = report.TotalGrandTotal;
            ViewBag.TotalCost = report.TotalCost;
            ViewBag.TotalGrossProfit = report.TotalGrossProfit;
            ViewBag.GrossMarginPercent = report.GrossMarginPercent;

            ViewBag.EInvoiceRequestedCount = report.EInvoiceRequestedCount;
            ViewBag.EInvoiceIssuedCount = report.EInvoiceIssuedCount;
            ViewBag.EInvoicePercent = report.EInvoicePercent;

            ViewBag.Series = report.Series;
            ViewBag.TopProducts = report.TopProducts;
            ViewBag.OrderRows = report.OrderRows;

            // Chỉ số hiện trạng toàn hệ thống (hiển thị trên panel bên phải Dashboard)
            decimal inventoryValue = _db.ProductVariants
                .AsNoTracking()
                .Where(v => v.IsActive && v.Products.IsActive)
                .Select(v => (decimal?)(v.StockQty * v.CostPrice))
                .Sum() ?? 0m;

            var codOrders = _db.Orders
                .AsNoTracking()
                .Where(o => o.PaymentMethod == "COD")
                .Select(o => new { o.OrderStatus, o.PaymentStatus, o.GrandTotal })
                .ToList();

            decimal codPendingAmount = codOrders
                .Where(o => !IsCancelledStatus(o.OrderStatus) && !IsPaidStatus(o.PaymentStatus))
                .Sum(o => o.GrandTotal);

            ViewBag.InventoryValue = inventoryValue;
            ViewBag.CodPendingAmount = codPendingAmount;
            ViewBag.TotalProducts = _db.Products.Count(p => p.IsActive);
            ViewBag.TotalCustomers = _db.Users.Count(u => !u.IsDeleted && u.Role == "User");
            ViewBag.LowStockVariants = _db.ProductVariants.Count(v => v.IsActive && v.Products.IsActive && v.StockQty <= 5);

            // Trả về strongly-typed DashboardViewModel dùng chung với Minh Anh & Ngân (vẫn giữ nguyên ViewBag)
            var viewModel = MapToDashboardViewModel(report, inventoryValue, codPendingAmount);
            return View(viewModel);
        }

        // GET: /Admin/Dashboard/ExportExcel
        // Xuất file CSV UTF-8 (có BOM) mở trực tiếp bằng Excel, không cần cài NuGet
        public ActionResult ExportExcel(string periodType = "month", int? year = null, int? month = null, int? quarter = null)
        {
            var report = BuildReport(periodType, year, month, quarter);
            var sb = new StringBuilder();

            sb.AppendLine("Mã đơn,Ngày tạo,Khách hàng,Số điện thoại,MST,Tên đơn vị,Số HĐĐT,Phương thức TT,Trạng thái đơn,Trạng thái TT,Doanh thu trước VAT,Tiền VAT,Giảm giá,Tổng thanh toán,Giá vốn,Lãi gộp");

            foreach (var row in report.OrderRows)
            {
                var o = row.Order;
                sb.AppendLine(string.Join(",",
                    CsvCell(o.OrderCode),
                    CsvCell(o.CreatedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)),
                    CsvCell(o.CustomerName),
                    CsvCell(o.Phone, forceText: true),
                    CsvCell(o.TaxCode, forceText: !string.IsNullOrEmpty(o.TaxCode)),
                    CsvCell(o.CompanyName),
                    CsvCell(o.InvoiceNo),
                    CsvCell(o.PaymentMethod),
                    CsvCell(o.OrderStatus),
                    CsvCell(o.PaymentStatus),
                    FormatCsvNumber(row.RevenueBeforeVat),
                    FormatCsvNumber(row.VatAmount),
                    FormatCsvNumber(row.DiscountAmount),
                    FormatCsvNumber(row.GrandTotal),
                    FormatCsvNumber(row.CostTotal),
                    FormatCsvNumber(row.GrossProfit)));
            }

            sb.AppendLine(string.Join(",",
                CsvCell("TỔNG CỘNG (" + report.PeriodLabel + ")"),
                CsvCell(report.TotalOrders + " đơn"),
                "",
                "",
                "",
                "",
                "",
                "",
                "",
                "",
                FormatCsvNumber(report.TotalRevenueBeforeVat),
                FormatCsvNumber(report.TotalVat),
                FormatCsvNumber(report.TotalDiscount),
                FormatCsvNumber(report.TotalGrandTotal),
                FormatCsvNumber(report.TotalCost),
                FormatCsvNumber(report.TotalGrossProfit)));

            var bom = Encoding.UTF8.GetPreamble();
            var contentBytes = Encoding.UTF8.GetBytes(sb.ToString());
            var result = new byte[bom.Length + contentBytes.Length];
            Buffer.BlockCopy(bom, 0, result, 0, bom.Length);
            Buffer.BlockCopy(contentBytes, 0, result, bom.Length, contentBytes.Length);

            string periodTag = report.PeriodType == "year"
                ? report.Year.ToString()
                : report.PeriodType == "quarter"
                    ? string.Format("Q{0}_{1}", report.Quarter, report.Year)
                    : string.Format("T{0:00}_{1}", report.Month, report.Year);

            string fileName = string.Format("BaoCao_DoanhThu_SageTech_{0}_{1}.csv",
                periodTag, DateTime.Now.ToString("yyyyMMdd_HHmm"));

            return File(result, "text/csv; charset=utf-8", fileName);
        }

        private DashboardReport BuildReport(string periodType, int? year, int? month, int? quarter)
        {
            // Mặc định kỳ thống kê theo ngày có đơn hàng mới nhất trong DB để tránh 0 ₫ khi qua năm mới (vd: 01/2027)
            DateTime anchorDate = _db.Orders
                .AsNoTracking()
                .Where(o => o.OrderStatus == "Hoàn tất")
                .Select(o => (DateTime?)o.CreatedAt)
                .Max()
                ?? _db.Orders.AsNoTracking().Select(o => (DateTime?)o.CreatedAt).Max()
                ?? DateTime.Now;

            string normalizedType = (periodType ?? "month").Trim().ToLowerInvariant();
            if (normalizedType != "quarter" && normalizedType != "year")
            {
                normalizedType = "month";
            }

            int selectedYear = year.HasValue ? Clamp(year.Value, 2000, 2100) : anchorDate.Year;
            int selectedMonth = month.HasValue ? Clamp(month.Value, 1, 12) : anchorDate.Month;
            int selectedQuarter = quarter.HasValue ? Clamp(quarter.Value, 1, 4) : ((anchorDate.Month - 1) / 3) + 1;

            DateTime startDate;
            DateTime endDateExclusive;
            string periodLabel;
            string chartUnit;

            if (normalizedType == "year")
            {
                startDate = new DateTime(selectedYear, 1, 1);
                endDateExclusive = startDate.AddYears(1);
                periodLabel = string.Format("Năm {0}", selectedYear);
                chartUnit = "Theo quý";
            }
            else if (normalizedType == "quarter")
            {
                int startMonth = (selectedQuarter - 1) * 3 + 1;
                startDate = new DateTime(selectedYear, startMonth, 1);
                endDateExclusive = startDate.AddMonths(3);
                periodLabel = string.Format("Quý {0}/{1}", selectedQuarter, selectedYear);
                chartUnit = "Theo tháng";
            }
            else
            {
                startDate = new DateTime(selectedYear, selectedMonth, 1);
                endDateExclusive = startDate.AddMonths(1);
                periodLabel = string.Format("Tháng {0:00}/{1}", selectedMonth, selectedYear);
                chartUnit = "Theo tuần";
            }

            // Kéo dữ liệu theo khoảng ngày trên SQL, tính VatHelper trong bộ nhớ để tránh lỗi dịch EF6
            var ordersInPeriod = _db.Orders
                .AsNoTracking()
                .Include(o => o.OrderDetails)
                .Where(o => o.CreatedAt >= startDate && o.CreatedAt < endDateExclusive)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            int cancelledCount = 0;
            int pendingCount = 0;
            decimal totalVat10 = 0m;
            decimal totalVat8 = 0m;
            var validRows = new List<DashboardOrderRow>();
            var topProductLines = new List<DashboardTopProduct>();

            foreach (var order in ordersInPeriod)
            {
                if (IsCancelledStatus(order.OrderStatus))
                {
                    cancelledCount++;
                    continue;
                }

                // Theo đặc tả kế toán v3.0: chỉ tính doanh thu, VAT & lãi gộp trên các đơn trạng thái "Hoàn tất"
                if (!IsCompletedStatus(order.OrderStatus))
                {
                    if (IsPendingStatus(order.OrderStatus))
                    {
                        pendingCount++;
                    }
                    continue;
                }

                decimal orderBeforeVat = 0m;
                decimal orderVat = 0m;
                decimal orderCost = 0m;

                if (order.OrderDetails != null && order.OrderDetails.Count > 0)
                {
                    foreach (var d in order.OrderDetails)
                    {
                        decimal lineInclVat = d.UnitPriceInclVatAtSale * d.Quantity;
                        decimal lineCost = d.CostPriceAtSale * d.Quantity;

                        // DB lưu VatRateAtSale dạng phần trăm (10.00 / 8.00) nên phải chia 100m
                        var breakdown = VatHelper.TachVatNguoc(lineInclVat, lineCost, d.VatRateAtSale / 100m);

                        orderBeforeVat += breakdown.DoanhThuTruocThue;
                        orderVat += breakdown.TienVat;
                        orderCost += lineCost;

                        if (d.VatRateAtSale == 10m)
                        {
                            totalVat10 += breakdown.TienVat;
                        }
                        else if (d.VatRateAtSale == 8m)
                        {
                            totalVat8 += breakdown.TienVat;
                        }

                        topProductLines.Add(new DashboardTopProduct
                        {
                            SKU = d.SkuSnapshot,
                            ProductName = d.ProductNameSnapshot,
                            TotalQty = d.Quantity,
                            RevenueBeforeVat = breakdown.DoanhThuTruocThue,
                            GrossProfit = breakdown.LaiGop
                        });
                    }
                }
                else
                {
                    orderBeforeVat = order.TotalBeforeVat;
                    orderVat = order.TotalVat;
                }

                decimal grossProfit = orderBeforeVat - order.DiscountAmount - orderCost;
                decimal grandTotal = orderBeforeVat + orderVat - order.DiscountAmount;

                validRows.Add(new DashboardOrderRow
                {
                    Order = order,
                    RevenueBeforeVat = orderBeforeVat,
                    VatAmount = orderVat,
                    DiscountAmount = order.DiscountAmount,
                    GrandTotal = grandTotal,
                    CostTotal = orderCost,
                    GrossProfit = grossProfit,
                    IsPending = IsPendingStatus(order.OrderStatus)
                });
            }

            // Nhóm biểu đồ bằng LINQ GroupBy / Sum đúng bố cục Dashboard/Index.cshtml (4 tuần / 3 tháng / 4 quý)
            var series = new List<DashboardSeriesPoint>();
            if (normalizedType == "month")
            {
                var groupedByWeek = validRows
                    .GroupBy(r =>
                    {
                        int w = ((r.Order.CreatedAt.Day - 1) / 7) + 1;
                        return w > 4 ? 4 : w;
                    })
                    .ToDictionary(g => g.Key, g => g.ToList());

                for (int week = 1; week <= 4; week++)
                {
                    List<DashboardOrderRow> bucket;
                    groupedByWeek.TryGetValue(week, out bucket);
                    series.Add(BuildChartPoint("Tuần " + week, bucket));
                }
            }
            else if (normalizedType == "quarter")
            {
                int startMonth = (selectedQuarter - 1) * 3 + 1;
                var groupedByMonth = validRows
                    .GroupBy(r => r.Order.CreatedAt.Month)
                    .ToDictionary(g => g.Key, g => g.ToList());

                for (int m = startMonth; m < startMonth + 3; m++)
                {
                    List<DashboardOrderRow> bucket;
                    groupedByMonth.TryGetValue(m, out bucket);
                    series.Add(BuildChartPoint(string.Format("T{0:00}", m), bucket));
                }
            }
            else
            {
                var groupedByQuarter = validRows
                    .GroupBy(r => ((r.Order.CreatedAt.Month - 1) / 3) + 1)
                    .ToDictionary(g => g.Key, g => g.ToList());

                for (int q = 1; q <= 4; q++)
                {
                    List<DashboardOrderRow> bucket;
                    groupedByQuarter.TryGetValue(q, out bucket);
                    series.Add(BuildChartPoint("Q" + q, bucket));
                }
            }

            var topProducts = topProductLines
                .GroupBy(x => x.SKU)
                .Select(g => new DashboardTopProduct
                {
                    SKU = g.Key,
                    ProductName = g.First().ProductName,
                    TotalQty = g.Sum(x => x.TotalQty),
                    RevenueBeforeVat = g.Sum(x => x.RevenueBeforeVat),
                    GrossProfit = g.Sum(x => x.GrossProfit)
                })
                .OrderByDescending(x => x.RevenueBeforeVat)
                .Take(5)
                .ToList();

            decimal totalRevenueBeforeVat = validRows.Sum(r => r.RevenueBeforeVat);
            decimal totalVat = validRows.Sum(r => r.VatAmount);
            decimal totalDiscount = validRows.Sum(r => r.DiscountAmount);
            decimal totalGrandTotal = validRows.Sum(r => r.GrandTotal);
            decimal totalCost = validRows.Sum(r => r.CostTotal);
            decimal totalGrossProfit = validRows.Sum(r => r.GrossProfit);

            decimal grossMarginPercent = totalRevenueBeforeVat > 0m
                ? Math.Round(totalGrossProfit * 100m / totalRevenueBeforeVat, 1, MidpointRounding.AwayFromZero)
                : 0m;

            decimal vat10Percent = totalVat > 0m
                ? Math.Round(totalVat10 * 100m / totalVat, 0, MidpointRounding.AwayFromZero)
                : 0m;
            decimal vat8Percent = totalVat > 0m
                ? (totalVat10 + totalVat8 == totalVat
                    ? 100m - vat10Percent
                    : Math.Round(totalVat8 * 100m / totalVat, 0, MidpointRounding.AwayFromZero))
                : 0m;

            int eInvoiceRequested = validRows.Count(r => r.Order.RequireVatInvoice);
            int eInvoiceIssued = validRows.Count(r => r.Order.RequireVatInvoice && !string.IsNullOrWhiteSpace(r.Order.InvoiceNo));
            decimal eInvoicePercent = eInvoiceRequested > 0
                ? Math.Round(eInvoiceIssued * 100m / eInvoiceRequested, 0, MidpointRounding.AwayFromZero)
                : 0m;

            return new DashboardReport
            {
                PeriodType = normalizedType,
                PeriodLabel = periodLabel,
                ChartUnit = chartUnit,
                Year = selectedYear,
                Month = selectedMonth,
                Quarter = selectedQuarter,
                TotalOrders = validRows.Count,
                PendingOrders = pendingCount,
                CancelledOrders = cancelledCount,
                TotalRevenueBeforeVat = totalRevenueBeforeVat,
                TotalVat = totalVat,
                TotalVat10 = totalVat10,
                TotalVat8 = totalVat8,
                Vat10Percent = vat10Percent,
                Vat8Percent = vat8Percent,
                TotalDiscount = totalDiscount,
                TotalGrandTotal = totalGrandTotal,
                TotalCost = totalCost,
                TotalGrossProfit = totalGrossProfit,
                GrossMarginPercent = grossMarginPercent,
                EInvoiceRequestedCount = eInvoiceRequested,
                EInvoiceIssuedCount = eInvoiceIssued,
                EInvoicePercent = eInvoicePercent,
                OrderRows = validRows,
                Series = series,
                TopProducts = topProducts
            };
        }

        private static DashboardSeriesPoint BuildChartPoint(string label, List<DashboardOrderRow> bucket)
        {
            if (bucket == null || bucket.Count == 0)
            {
                return new DashboardSeriesPoint { Label = label };
            }

            return new DashboardSeriesPoint
            {
                Label = label,
                OrderCount = bucket.Count,
                RevenueBeforeVat = bucket.Sum(r => r.RevenueBeforeVat),
                VatAmount = bucket.Sum(r => r.VatAmount),
                CostTotal = bucket.Sum(r => r.CostTotal),
                GrossProfit = bucket.Sum(r => r.GrossProfit),
                GrandTotal = bucket.Sum(r => r.GrandTotal)
            };
        }

        private static DashboardViewModel MapToDashboardViewModel(DashboardReport report, decimal inventoryValue, decimal codPendingAmount)
        {
            decimal maxBarValue = 0m;
            if (report.Series != null && report.Series.Count > 0)
            {
                foreach (var pt in report.Series)
                {
                    if (pt.RevenueBeforeVat > maxBarValue) maxBarValue = pt.RevenueBeforeVat;
                    if (pt.GrossProfit > maxBarValue) maxBarValue = pt.GrossProfit;
                }
            }

            var chartPoints = (report.Series ?? new List<DashboardSeriesPoint>())
                .Select(pt => new DashboardChartPoint
                {
                    Label = pt.Label,
                    NetRevenue = pt.RevenueBeforeVat,
                    GrossProfit = pt.GrossProfit,
                    RevenueHeightPercent = maxBarValue > 0m && pt.RevenueBeforeVat > 0m
                        ? Math.Max(4, (int)Math.Round(pt.RevenueBeforeVat * 100m / maxBarValue, 0, MidpointRounding.AwayFromZero))
                        : 0,
                    ProfitHeightPercent = maxBarValue > 0m && pt.GrossProfit > 0m
                        ? Math.Max(4, (int)Math.Round(pt.GrossProfit * 100m / maxBarValue, 0, MidpointRounding.AwayFromZero))
                        : 0
                })
                .ToList();

            var ledgerRows = (report.OrderRows ?? new List<DashboardOrderRow>())
                .Select(r =>
                {
                    var o = r.Order;
                    var rates = o.OrderDetails != null && o.OrderDetails.Count > 0
                        ? o.OrderDetails.Select(d => d.VatRateAtSale.ToString("0.##", CultureInfo.InvariantCulture) + "%").Distinct().ToList()
                        : new List<string>();

                    bool invPending = o.RequireVatInvoice && string.IsNullOrWhiteSpace(o.InvoiceNo);
                    string invBadge = !o.RequireVatInvoice
                        ? "Bán lẻ"
                        : (invPending ? "Chờ xuất HĐ" : o.InvoiceNo);

                    return new DashboardLedgerRow
                    {
                        OrderId = o.OrderId,
                        OrderCode = o.OrderCode,
                        CreatedAt = o.CreatedAt,
                        CustomerName = o.CustomerName,
                        TaxCodeDisplay = !string.IsNullOrWhiteSpace(o.TaxCode) ? "MST: " + o.TaxCode : "Khách lẻ",
                        GrandTotal = r.GrandTotal,
                        NetRevenue = r.RevenueBeforeVat,
                        VatAmount = r.VatAmount,
                        VatRateLabel = rates.Count > 0 ? string.Join(" + ", rates) : "—",
                        Cogs = r.CostTotal,
                        GrossProfit = r.GrossProfit,
                        PaymentMethod = o.PaymentMethod,
                        OrderStatus = o.OrderStatus,
                        RequireVatInvoice = o.RequireVatInvoice,
                        InvoiceNo = o.InvoiceNo,
                        InvoiceBadgeText = invBadge,
                        InvoicePending = invPending
                    };
                })
                .ToList();

            return new DashboardViewModel
            {
                Period = report.PeriodType,
                PeriodTitle = report.PeriodLabel,
                PeriodDescription = string.Format("Kỳ thống kê: {0} · Chỉ tính đơn Hoàn tất (Giá đã gồm VAT)", report.PeriodLabel),
                ChartUnitLabel = report.ChartUnit,
                CompletedOrderCount = report.TotalOrders,
                GrossTotal = report.TotalGrandTotal,
                NetRevenue = report.TotalRevenueBeforeVat,
                TotalVat = report.TotalVat,
                Vat10Amount = report.TotalVat10,
                Vat8Amount = report.TotalVat8,
                TotalCogs = report.TotalCost,
                GrossProfit = report.TotalGrossProfit,
                GrossMarginPercent = report.GrossMarginPercent,
                Vat10Percent = (int)report.Vat10Percent,
                Vat8Percent = (int)report.Vat8Percent,
                InvoiceIssuedPercent = (int)report.EInvoicePercent,
                InvoiceIssuedCount = report.EInvoiceIssuedCount,
                InvoiceRequiredCount = report.EInvoiceRequestedCount,
                InventoryValue = inventoryValue,
                CodPendingAmount = codPendingAmount,
                ChartPoints = chartPoints,
                LedgerRows = ledgerRows
            };
        }

        private static bool IsCompletedStatus(string status)
        {
            string s = (status ?? string.Empty).Trim().ToLowerInvariant();
            return s == "hoàn tất" || s == "hoan tat" || s == "completed" || s == "delivered";
        }

        private static bool IsCancelledStatus(string status)
        {
            string s = (status ?? string.Empty).Trim().ToLowerInvariant();
            return s == "cancelled" || s == "canceled" || s == "đã hủy" || s == "da huy";
        }

        private static bool IsPendingStatus(string status)
        {
            string s = (status ?? string.Empty).Trim().ToLowerInvariant();
            return s == "pending" || s == "chờ xác nhận" || s == "cho xac nhan" || s == "chờ duyệt" || s == "cho duyet";
        }

        private static bool IsPaidStatus(string paymentStatus)
        {
            string s = (paymentStatus ?? string.Empty).Trim().ToLowerInvariant();
            return s == "đã thanh toán" || s == "da thanh toan" || s == "paid";
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private static string FormatCsvNumber(decimal value)
        {
            return value.ToString("0", CultureInfo.InvariantCulture);
        }

        private static string CsvCell(string value, bool forceText = false)
        {
            string s = value ?? string.Empty;
            if (s.Length > 0 && (s[0] == '=' || s[0] == '+' || s[0] == '-' || s[0] == '@' || s[0] == '\t' || s[0] == '\r'))
            {
                s = "'" + s;
            }
            if (forceText && s.Length > 0)
            {
                s = "'" + s;
            }
            s = s.Replace("\"", "\"\"");
            return "\"" + s + "\"";
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}