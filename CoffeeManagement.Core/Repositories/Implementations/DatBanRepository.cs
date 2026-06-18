using CoffeeManagement.Core.Repositories.Interfaces;
using CoffeeManagement.Core.Data;
using CoffeeManagement.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace CoffeeManagement.Core.Repositories.Implementations
{
    public class DatBanRepository : IDatBanRepository
    {
        private readonly ApplicationDbContext _context;

        public DatBanRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DatBan>> GetAllAsync()
        {
            return await _context.DatBans
                .Include(d => d.Ban)
                .ToListAsync();
        }

        public async Task<DatBan?> GetByIdAsync(int id)
        {
            return await _context.DatBans
                .Include(d => d.Ban)
                .FirstOrDefaultAsync(d => d.MaDatBan == id);
        }

        public async Task AddAsync(DatBan datBan)
        {
            await _context.DatBans.AddAsync(datBan);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(DatBan datBan)
        {
            _context.DatBans.Update(datBan);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var datBan = await _context.DatBans.FindAsync(id);
            if (datBan != null)
            {
                _context.DatBans.Remove(datBan);
                await _context.SaveChangesAsync();
            }
        }
    }
}
