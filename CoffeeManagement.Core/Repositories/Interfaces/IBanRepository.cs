using CoffeeManagement.Core.Models;

namespace CoffeeManagement.Core.Repositories.Interfaces
{
    public interface IBanRepository
    {
        Task<IEnumerable<Ban>> GetAllAsync();
        Task<Ban?> GetByIdAsync(int id);
    }
}
