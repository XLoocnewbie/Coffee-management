using CoffeeManagement.Core.Data;
using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Repositories.Interfaces;
using CoffeeManagement.Core.Services.Interfaces;

namespace CoffeeManagement.Core.Services.Implementations
{
    public class BanService : IBanService
    {
        private readonly IBanRepository _banRepository;
        private readonly ApplicationDbContext _context; // Thêm dòng này

        public BanService(IBanRepository banRepository, ApplicationDbContext context)
        {
            _banRepository = banRepository ?? throw new ArgumentNullException(nameof(banRepository));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task UpdateAsync(Ban ban)
        {
            // Thêm kiểm tra null
            if (ban == null) throw new ArgumentNullException(nameof(ban));

            _context.Bans.Update(ban);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Ban>> GetAllAsync()
        {
            return await _banRepository.GetAllAsync();
        }

        public async Task<Ban?> GetByIdAsync(int id)
        {
            return await _context.Bans.FindAsync(id);
        }
    }
}
