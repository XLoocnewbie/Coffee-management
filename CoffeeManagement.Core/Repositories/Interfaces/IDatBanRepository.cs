using CoffeeManagement.Core.Models;

namespace CoffeeManagement.Core.Repositories.Interfaces
{
    public interface IDatBanRepository
    {
        Task<IEnumerable<DatBan>> GetAllAsync();
        Task<DatBan?> GetByIdAsync(int id);
        Task AddAsync(DatBan datBan);
        Task UpdateAsync(DatBan datBan);
        Task DeleteAsync(int id);
    }
}
