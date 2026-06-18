using CoffeeManagement.Core.Models.ViewModels;
using CoffeeManagement.Core.Repositories.Interfaces;
using CoffeeManagement.Core.Services.Interfaces;

namespace CoffeeManagement.Core.Services.Implementations
{
    public class RevenueService : IRevenueService
    {
        private readonly IRevenueRepository _repository;

        public RevenueService(IRevenueRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<RevenueViewModel>> GetDailyRevenueAsync()
        {
            return await _repository.GetDailyRevenueAsync();
        }

        public async Task<List<RevenueViewModel>> GetWeeklyRevenueAsync()
        {
            return await _repository.GetWeeklyRevenueAsync();
        }

        public async Task<List<ProductRevenueViewModel>> GetRevenueByProductAsync()
        {
            return await _repository.GetRevenueByProductAsync();
        }

        public async Task<List<RevenueViewModel>> GetRevenueByProductDetailAsync(int maSP)
        {
            return await _repository.GetRevenueByProductDetailAsync(maSP);
        }

        public async Task<List<RevenueViewModel>> GetWeeklyRevenueByProductAsync(int maSP)
        {
            return await _repository.GetWeeklyRevenueByProductAsync(maSP);
        }
    }
}
