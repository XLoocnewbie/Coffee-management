using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Repositories.Interfaces;
using CoffeeManagement.Core.Services.Interfaces;

namespace CoffeeManagement.Core.Services.Implementations
{
    public class SanPhamService : ISanPhamService
    {
        private readonly ISanPhamRepository _sanPhamRepo;

        public SanPhamService(ISanPhamRepository sanPhamRepo)
        {
            _sanPhamRepo = sanPhamRepo;
        }

        public async Task<IEnumerable<SanPham>> GetAllAsync()
        {
            return await _sanPhamRepo.GetAllAsync();
        }

        public async Task AddAsync(SanPham sanPham)
        {
            await _sanPhamRepo.AddAsync(sanPham);
        }
    }

}
