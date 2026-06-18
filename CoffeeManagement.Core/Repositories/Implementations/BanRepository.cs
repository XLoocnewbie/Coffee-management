using CoffeeManagement.Core.Data;
using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CoffeeManagement.Core.Repositories.Implementations
{
    public class BanRepository : IBanRepository
    {
        private readonly ApplicationDbContext _context;

        public BanRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Ban>> GetAllAsync()
        {
            return await _context.Bans.ToListAsync();
        }

        public async Task<Ban?> GetByIdAsync(int id)
        {
            return await _context.Bans.FindAsync(id);
        }
    }
}
