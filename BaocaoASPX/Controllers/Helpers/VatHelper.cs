using System;

namespace BaocaoASPX.Controllers.Helpers
{
    public class VatBreakdown
    {
        public decimal TongTienGomVat { get; set; }
        public decimal DoanhThuTruocThue { get; set; }
        public decimal TienVat { get; set; }
        public decimal GiaVon { get; set; }
        public decimal LaiGop { get; set; }
    }

    public static class VatHelper
    {
        /// <summary>
        /// Bóc tách doanh thu trước thuế, tiền VAT và lãi gộp từ giá bán đã gồm VAT.
        /// Đảm bảo DoanhThuTruocThue + TienVat luôn bằng đúng TongTienGomVat.
        /// </summary>
        public static VatBreakdown TachVatNguoc(decimal giaGomVat, decimal giaVon = 0m, decimal thueSuat = 0.10m)
        {
            if (thueSuat < 0m)
            {
                throw new ArgumentOutOfRangeException(nameof(thueSuat), "Thuế suất không được âm.");
            }

            decimal doanhThuTruocThue = Math.Round(giaGomVat / (1m + thueSuat), 0, MidpointRounding.AwayFromZero);
            decimal tienVat = giaGomVat - doanhThuTruocThue;
            decimal laiGop = doanhThuTruocThue - giaVon;

            return new VatBreakdown
            {
                TongTienGomVat = giaGomVat,
                DoanhThuTruocThue = doanhThuTruocThue,
                TienVat = tienVat,
                GiaVon = giaVon,
                LaiGop = laiGop
            };
        }
    }
}