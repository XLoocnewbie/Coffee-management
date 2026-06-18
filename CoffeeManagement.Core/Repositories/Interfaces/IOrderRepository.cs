using CoffeeManagement.Core.Models;

namespace CoffeeManagement.Core.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetAllAsync();
        Task<Order?> GetByIdAsync(int id);
        Task CreateOrderAsync(int maDatBan, List<ChiTietOrder> chiTietOrders);
        Task<List<Order>> GetOrdersByDatBanIdsAsync(List<int> datBanIds);
        Task DeleteOrderAsync(int maOrder);
    }
}
