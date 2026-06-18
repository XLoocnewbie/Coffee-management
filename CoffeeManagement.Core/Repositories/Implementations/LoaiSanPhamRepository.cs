using CoffeeManagement.Core.Data;
using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Repositories.Interfaces;

namespace CoffeeManagement.Core.Repositories.Implementations
{
    public class LoaiSanPhamRepository : Repository<LoaiSanPham>, ILoaiSanPhamRepository
    {
        public LoaiSanPhamRepository(ApplicationDbContext context) : base(context) { }
    }
}
