using CoffeeManagement.Core.Data;
using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CoffeeManagement.Core.Repositories.Implementations
{
    public class SanPhamRepository : ISanPhamRepository
    {
        private readonly ApplicationDbContext _context;

        public SanPhamRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SanPham>> GetAllAsync()
        {
            return await _context.SanPhams
                .Include(sp => sp.LoaiSanPham)
                .ToListAsync();
        }

        public async Task<SanPham?> GetByIdAsync(int id)
        {
            return await _context.SanPhams.FindAsync(id);
        }

        public async Task AddAsync(SanPham sanPham)
        {
            _context.SanPhams.Add(sanPham);
            await _context.SaveChangesAsync();
        }
    


    public IEnumerable<LoaiSanPham> GetLoaiSanPhams() =>
            _context.LoaiSanPhams.AsNoTracking().ToList();

        public IEnumerable<NguyenLieu> GetNguyenLieus() =>
            _context.NguyenLieus.AsNoTracking().ToList();
    }
}
