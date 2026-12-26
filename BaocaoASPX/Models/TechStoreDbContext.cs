using System.Data.Entity;
using BaocaoASPX.Models.Entities;

namespace BaocaoASPX.Models
{
    public class TechStoreDbContext : DbContext
    {
        public TechStoreDbContext() : base("name=TechStoreConnection")
        {
        }

        public DbSet<DanhMuc> DanhMucs { get; set; }
        public DbSet<ThuongHieu> ThuongHieus { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<DonHang> DonHangs { get; set; }
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }
    }
}
