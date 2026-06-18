using CoffeeManagement.Core.Models;

namespace CoffeeManagement.Core.Services.Interfaces
{
    public interface IBanService
    {
        Task<IEnumerable<Ban>> GetAllAsync();
        Task<Ban?> GetByIdAsync(int id);
        Task UpdateAsync(Ban ban);
    }
}
