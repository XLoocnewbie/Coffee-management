using CoffeeManagement.Core.Data;
using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace CoffeeManagement.Core.Repositories.Implementations
{
    public class ChiTietHoaDonRepository : Repository<ChiTietHoaDon>, IChiTietHoaDonRepository
    {
        private readonly ApplicationDbContext _context;

        public ChiTietHoaDonRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<ChiTietHoaDon> GetByHoaDonId(int hoaDonId)
        {
            return _context.ChiTietHoaDons
                .Where(ct => ct.MaHD == hoaDonId) // dùng MaHD
                .Include(ct => ct.SanPham)
                .ToList();
        }
    }
}
