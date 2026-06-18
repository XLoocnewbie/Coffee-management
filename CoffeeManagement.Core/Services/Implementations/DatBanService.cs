using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Repositories.Interfaces;
using CoffeeManagement.Core.Services.Interfaces;

namespace CoffeeManagement.Core.Services.Implementations
{
    public class DatBanService : IDatBanService
    {
        private readonly IDatBanRepository _datBanRepository;

        public DatBanService(IDatBanRepository datBanRepository)
        {
            _datBanRepository = datBanRepository;
        }

        public Task<IEnumerable<DatBan>> GetAllAsync()
        {
            return _datBanRepository.GetAllAsync();
        }

        public Task<DatBan?> GetByIdAsync(int id)
        {
            return _datBanRepository.GetByIdAsync(id);
        }

        public Task AddAsync(DatBan datBan)
        {
            return _datBanRepository.AddAsync(datBan);
        }

        public Task UpdateAsync(DatBan datBan)
        {
            return _datBanRepository.UpdateAsync(datBan);
        }

        public Task DeleteAsync(int id)
        {
            return _datBanRepository.DeleteAsync(id);
        }
    }
}
