using CoffeeManagement.Core.Data;
using CoffeeManagement.Core.Models.ViewModels;
using CoffeeManagement.Core.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace CoffeeManagement.Core.Repositories.Implementations
{
    public class RevenueRepository : IRevenueRepository
    {
        private readonly ApplicationDbContext _context;

        public RevenueRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Tính doanh thu theo ngày
        public async Task<List<RevenueViewModel>> GetDailyRevenueAsync()
        {
            var query = from o in _context.Orders
                        from ct in o.ChiTietOrders
                        group new { ct.SoLuong, ct.DonGia } by o.NgayOrder.Date into g
                        select new RevenueViewModel
                        {
                            Ngay = g.Key,
                            DoanhThu = g.Sum(x => x.SoLuong * x.DonGia)
                        };

            return await query
                .OrderByDescending(x => x.Ngay)
                .ToListAsync();
        }

        // Tính doanh thu theo tuần (tuần bắt đầu từ thứ Hai)
        public async Task<List<RevenueViewModel>> GetWeeklyRevenueAsync()
        {
            var query = from o in _context.Orders
                        from ct in o.ChiTietOrders
                        select new
                        {
                            o.NgayOrder,
                            ct.SoLuong,
                            ct.DonGia
                        };

            var result = query
                .AsEnumerable()
                .GroupBy(x =>
                    x.NgayOrder.Date.AddDays(
                        -(x.NgayOrder.DayOfWeek == DayOfWeek.Sunday ? 6 : x.NgayOrder.DayOfWeek - DayOfWeek.Monday)))
                .Select(g => new RevenueViewModel
                {
                    Ngay = g.Key,
                    DoanhThu = g.Sum(x => x.SoLuong * x.DonGia)
                })
                .OrderByDescending(x => x.Ngay)
                .ToList();

            return await Task.FromResult(result);
        }

        // Tính doanh thu tổng hợp theo món (sản phẩm)
        public async Task<List<ProductRevenueViewModel>> GetRevenueByProductAsync()
        {
            var query = from ct in _context.ChiTietOrders
                        join sp in _context.SanPhams on ct.MaSP equals sp.MaSP
                        group new { ct.SoLuong, ct.DonGia } by new { ct.MaSP, sp.TenSP } into g
                        select new ProductRevenueViewModel
                        {
                            MaSP = g.Key.MaSP,
                            TenSP = g.Key.TenSP,
                            SoLuong = g.Sum(x => x.SoLuong),
                            DoanhThu = g.Sum(x => x.SoLuong * x.DonGia)
                        };

            return await query
                .OrderByDescending(x => x.DoanhThu)
                .ToListAsync();
        }

        // Chi tiết doanh thu theo ngày của một món cụ thể
        public async Task<List<RevenueViewModel>> GetRevenueByProductDetailAsync(int maSP)
        {
            var query = from o in _context.Orders
                        from ct in o.ChiTietOrders
                        where ct.MaSP == maSP
                        group new { ct.SoLuong, ct.DonGia } by o.NgayOrder.Date into g
                        select new RevenueViewModel
                        {
                            Ngay = g.Key,
                            DoanhThu = g.Sum(x => x.SoLuong * x.DonGia)
                        };

            return await query
                .OrderBy(x => x.Ngay)
                .ToListAsync();
        }

        // Chi tiết doanh thu theo tuần của một món cụ thể
        public async Task<List<RevenueViewModel>> GetWeeklyRevenueByProductAsync(int maSP)
        {
            var query = from o in _context.Orders
                        from ct in o.ChiTietOrders
                        where ct.MaSP == maSP
                        select new
                        {
                            o.NgayOrder,
                            ct.SoLuong,
                            ct.DonGia
                        };

            var result = query
                .AsEnumerable()
                .GroupBy(x =>
                    x.NgayOrder.Date.AddDays(
                        -(x.NgayOrder.DayOfWeek == DayOfWeek.Sunday ? 6 : x.NgayOrder.DayOfWeek - DayOfWeek.Monday)))
                .Select(g => new RevenueViewModel
                {
                    Ngay = g.Key,
                    DoanhThu = g.Sum(x => x.SoLuong * x.DonGia)
                })
                .OrderBy(x => x.Ngay)
                .ToList();

            return await Task.FromResult(result);
        }
    }
}
