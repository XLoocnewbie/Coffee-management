using CoffeeManagement.Core.Models.ViewModels;

namespace CoffeeManagement.Core.Repositories.Interfaces
{
    public interface IRevenueRepository
    {
        Task<List<RevenueViewModel>> GetDailyRevenueAsync();
        Task<List<RevenueViewModel>> GetWeeklyRevenueAsync();
        Task<List<ProductRevenueViewModel>> GetRevenueByProductAsync();
        Task<List<RevenueViewModel>> GetRevenueByProductDetailAsync(int maSP);
        Task<List<RevenueViewModel>> GetWeeklyRevenueByProductAsync(int maSP);
    }
}
