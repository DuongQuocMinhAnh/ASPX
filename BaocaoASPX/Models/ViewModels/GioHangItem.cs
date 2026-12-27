namespace BaocaoASPX.Models.ViewModels
{
    public class GioHangItem
    {
        public int VariantId { get; set; }
        public int ProductId { get; set; }
        public string SKU { get; set; }
        public string ProductName { get; set; }
        public string Capacity { get; set; }
        public string ColorName { get; set; }
        public string ImageUrl { get; set; }
        public decimal SalePriceInclVat { get; set; }
        public decimal VatRate { get; set; }
        public int StockQty { get; set; }
        public int Quantity { get; set; }

        public decimal LineTotalInclVat => SalePriceInclVat * Quantity;
    }
}
