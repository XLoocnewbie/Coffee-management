using CoffeeManagement.Core.Data;
using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CoffeeManagement.Core.Repositories.Implementations
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _context.Orders
                .Include(o => o.ChiTietOrders)
                .ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.ChiTietOrders)
                .FirstOrDefaultAsync(o => o.MaOrder == id);
        }

        public async Task CreateOrderAsync(int maDatBan, List<ChiTietOrder> chiTietOrders)
        {
            var newOrder = new Order
            {
                MaDatBan = maDatBan,
                NgayOrder = DateTime.Now,
                ChiTietOrders = chiTietOrders
            };

            _context.Orders.Add(newOrder);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Order>> GetOrdersByDatBanIdsAsync(List<int> datBanIds)
        {
            return await _context.Orders
                .Include(o => o.ChiTietOrders)
                .Where(o => datBanIds.Contains((int)o.MaDatBan))
                .ToListAsync();
        }

        public async Task DeleteOrderAsync(int maOrder)
        {
            var order = await _context.Orders
                .Include(o => o.ChiTietOrders)
                .FirstOrDefaultAsync(o => o.MaOrder == maOrder);

            if (order != null)
            {
                _context.ChiTietOrders.RemoveRange(order.ChiTietOrders);
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
        }
    }
}
