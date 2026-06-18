using CoffeeManagement.Core.Models;

namespace CoffeeManagement.Core.Services.Interfaces
{
    public interface ISanPhamService
    {
        Task<IEnumerable<SanPham>> GetAllAsync();
        Task AddAsync(SanPham sanPham);
    }

}

