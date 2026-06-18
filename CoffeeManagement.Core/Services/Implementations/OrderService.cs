using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Repositories.Interfaces;
using CoffeeManagement.Core.Services.Interfaces;

namespace CoffeeManagement.Core.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public Task<IEnumerable<Order>> GetAllAsync()
        {
            return _orderRepository.GetAllAsync();
        }

        public Task<Order?> GetByIdAsync(int id)
        {
            return _orderRepository.GetByIdAsync(id);
        }

        // OrderService.cs
        public async Task CreateOrderAsync(int maDatBan, List<ChiTietOrder> chiTietOrders)
        {
            await _orderRepository.CreateOrderAsync(maDatBan, chiTietOrders);
        }

        public Task<List<Order>> GetOrdersByDatBanIdsAsync(List<int> datBanIds)
        {
            return _orderRepository.GetOrdersByDatBanIdsAsync(datBanIds);
        }

        public Task DeleteOrderAsync(int maOrder)
        {
            return _orderRepository.DeleteOrderAsync(maOrder);
        }
    }
}
