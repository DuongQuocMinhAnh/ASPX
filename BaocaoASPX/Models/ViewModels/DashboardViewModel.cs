using System;
using System.Collections.Generic;

namespace BaocaoASPX.Models.ViewModels
{
    public class DashboardViewModel
    {
        public string Period { get; set; } = "month";
        public string PeriodTitle { get; set; }
        public string PeriodDescription { get; set; }
        public string ChartUnitLabel { get; set; }

        public int SelectedYear { get; set; }
        public int SelectedMonth { get; set; }
        public int SelectedQuarter { get; set; }
        public List<int> AvailableYears { get; set; } = new List<int>();

        public int CompletedOrderCount { get; set; }
        public decimal GrossTotal { get; set; }
        public decimal NetRevenue { get; set; }
        public decimal TotalVat { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal Vat10Amount { get; set; }
        public decimal Vat8Amount { get; set; }
        public decimal TotalCogs { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal GrossMarginPercent { get; set; }

        public int Vat10Percent { get; set; }
        public int Vat8Percent { get; set; }
        public int InvoiceIssuedPercent { get; set; }
        public int InvoiceIssuedCount { get; set; }
        public int InvoiceRequiredCount { get; set; }

        public decimal InventoryValue { get; set; }
        public decimal CodPendingAmount { get; set; }

        public List<DashboardChartPoint> ChartPoints { get; set; } = new List<DashboardChartPoint>();
        public List<DashboardLedgerRow> LedgerRows { get; set; } = new List<DashboardLedgerRow>();
    }

    public class DashboardChartPoint
    {
        public string Label { get; set; }
        public decimal NetRevenue { get; set; }
        public decimal GrossProfit { get; set; }
        public int RevenueHeightPercent { get; set; }
        public int ProfitHeightPercent { get; set; }
    }

    public class DashboardLedgerRow
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CustomerName { get; set; }
        public string TaxCodeDisplay { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal NetRevenue { get; set; }
        public decimal VatAmount { get; set; }
        public string VatRateLabel { get; set; }
        public decimal Cogs { get; set; }
        public decimal GrossProfit { get; set; }
        public string PaymentMethod { get; set; }
        public string OrderStatus { get; set; }
        public bool RequireVatInvoice { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceBadgeText { get; set; }
        public bool InvoicePending { get; set; }
    }
}