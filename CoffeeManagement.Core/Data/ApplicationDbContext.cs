using CoffeeManagement.Core.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CoffeeManagement.Core.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        private readonly IConfiguration _configuration;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IConfiguration configuration)
            : base(options)
        {
            _configuration = configuration;
        }

        // DbSet
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<LoaiSanPham> LoaiSanPhams { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }
        public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
        public DbSet<NguyenLieu> NguyenLieus { get; set; }
        public DbSet<Kho> Khos { get; set; }
        public DbSet<NhaCungCap> NhaCungCaps { get; set; }
        public DbSet<NhapHang> NhapHangs { get; set; }
        public DbSet<ChiTietNhapHang> ChiTietNhapHangs { get; set; }
        public DbSet<Ban> Bans { get; set; }
        public DbSet<DatBan> DatBans { get; set; }
        public DbSet<Size> Sizes { get; set; }
        public DbSet<GioHang> GioHangs { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<SanPhamNguyenLieu> SanPhamNguyenLieus { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<ChiTietOrder> ChiTietOrders { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    _configuration.GetConnectionString("DefaultConnection"),
                    sql => sql.MigrationsAssembly("CoffeeManagement.API") // 🚀 chỉ định nơi lưu Migration
                                      .UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)
                );
            }
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ConfigureDecimalPrecision(modelBuilder);
            ConfigureRelationships(modelBuilder);
        }

        private void ConfigureDecimalPrecision(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ChiTietHoaDon>().Property(ct => ct.GiaBan).HasPrecision(18, 2);
            modelBuilder.Entity<ChiTietNhapHang>().Property(ct => ct.GiaNhap).HasPrecision(18, 2);
            modelBuilder.Entity<HoaDon>().Property(h => h.TongTien).HasPrecision(18, 2);
            modelBuilder.Entity<NguyenLieu>().Property(nl => nl.DonGia).HasPrecision(18, 2);
            modelBuilder.Entity<ApplicationUser>().Property(nv => nv.Luong).HasPrecision(18, 2);
            modelBuilder.Entity<NhapHang>().Property(nh => nh.TongTien).HasPrecision(18, 2);
            modelBuilder.Entity<SanPham>().Property(sp => sp.GiaBan).HasPrecision(18, 2);
            modelBuilder.Entity<CartItem>().Property(ci => ci.GiaBan).HasPrecision(18, 2);
            modelBuilder.Entity<Size>().Property(s => s.GiaSize).HasPrecision(18, 2);
        }


        private void ConfigureRelationships(ModelBuilder modelBuilder)
        {
            // 1. Quan hệ Hóa đơn
            modelBuilder.Entity<HoaDon>()
                .HasOne(h => h.KhachHang)
                .WithMany(u => u.HoaDonsAsCustomer)
                .HasForeignKey(h => h.KhachHangId)
                .OnDelete(DeleteBehavior.Restrict); // hoặc .Cascade nếu muốn xóa theo

            modelBuilder.Entity<HoaDon>()
                .HasOne(h => h.NhanVien)
                .WithMany(u => u.HoaDonsAsEmployee)
                .HasForeignKey(h => h.NhanVienId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. Chi tiết hóa đơn
            modelBuilder.Entity<ChiTietHoaDon>()
                .HasOne(ct => ct.HoaDon)
                .WithMany(h => h.ChiTietHoaDons)
                .HasForeignKey(ct => ct.MaHD);

            modelBuilder.Entity<ChiTietHoaDon>()
                .HasOne(ct => ct.SanPham)
                .WithMany(sp => sp.ChiTietHoaDons)
                .HasForeignKey(ct => ct.MaSP);

            // 3. Nhập hàng
            modelBuilder.Entity<NhapHang>()
                .HasOne(nh => nh.NhaCungCap)
                .WithMany(ncc => ncc.NhapHangs)
                .HasForeignKey(nh => nh.MaNCC);

            modelBuilder.Entity<ChiTietNhapHang>()
                .HasOne(ct => ct.NhapHang)
                .WithMany(nh => nh.ChiTietNhapHangs)
                .HasForeignKey(ct => ct.MaNH);

            modelBuilder.Entity<ChiTietNhapHang>()
                .HasOne(ct => ct.NguyenLieu)
                .WithMany(nl => nl.ChiTietNhapHangs)
                .HasForeignKey(ct => ct.MaNL);

            // 4. Sản phẩm - Nguyên liệu
            modelBuilder.Entity<SanPhamNguyenLieu>()
                .HasKey(spnl => new { spnl.SanPhamId, spnl.NguyenLieuId });

            modelBuilder.Entity<SanPhamNguyenLieu>()
                .HasOne(spnl => spnl.SanPham)
                .WithMany(sp => sp.SanPhamNguyenLieus)
                .HasForeignKey(spnl => spnl.SanPhamId);

            modelBuilder.Entity<SanPhamNguyenLieu>()
                .HasOne(spnl => spnl.NguyenLieu)
                .WithMany(nl => nl.SanPhamNguyenLieus)
                .HasForeignKey(spnl => spnl.NguyenLieuId);

			// 5. Kho
			modelBuilder.Entity<NguyenLieu>()
	            .HasOne(nl => nl.Kho)
	            .WithMany(k => k.NguyenLieus)
	            .HasForeignKey(nl => nl.MaKho);

			// 6. Size
			modelBuilder.Entity<Size>()
                .HasOne(s => s.SanPham)
                .WithMany(sp => sp.Sizes)
                .HasForeignKey(s => s.MaSP);

            // 7. Giỏ hàng
            modelBuilder.Entity<GioHang>()
                .HasOne(g => g.ApplicationUser)
                .WithOne(u => u.GioHang)
                .HasForeignKey<GioHang>(g => g.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade); // Xoá user thì xoá luôn giỏ hàng (tùy bạn)

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.GioHang)
                .WithMany(g => g.CartItems)
                .HasForeignKey(ci => ci.GioHangId);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.SanPham)
                .WithMany()
                .HasForeignKey(ci => ci.MaSP);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Size)
                .WithMany()
                .HasForeignKey(ci => ci.MaSize);

            // 8. Đặt bàn
            modelBuilder.Entity<DatBan>()
                .HasOne(db => db.Ban)
                .WithMany(b => b.DatBans)
                .HasForeignKey(db => db.MaBan);

            modelBuilder.Entity<DatBan>()
                .HasOne(d => d.KhachHang)
                .WithMany(u => u.DatBans)
                .HasForeignKey(d => d.KhachHangId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<SanPham>()
                .HasOne(p => p.LoaiSanPham)
                .WithMany(c => c.SanPhams)
                .HasForeignKey(p => p.MaLoaiSP)
                .OnDelete(DeleteBehavior.Restrict); // Hoặc NoAction
            modelBuilder.Entity<ApplicationUser>()
                .HasMany(u => u.RefreshTokens)
                .WithOne(rt => rt.User)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Order>()
                .HasOne(o => o.DatBan)
                .WithMany(d => d.Orders)
                .HasForeignKey(o => o.MaDatBan)
                .OnDelete(DeleteBehavior.Restrict); // Ngăn xóa Order khi xóa DatBan
            modelBuilder.Entity<ApplicationUser>()
                .HasMany(u => u.RefreshTokens)
                .WithOne(rt => rt.User)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
