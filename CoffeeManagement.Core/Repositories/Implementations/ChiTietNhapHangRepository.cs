using CoffeeManagement.Core.Data;
using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Repositories.Interfaces;

namespace CoffeeManagement.Core.Repositories.Implementations
{
    public class ChiTietNhapHangRepository : Repository<ChiTietNhapHang>, IChiTietNhapHangRepository
    {
        public ChiTietNhapHangRepository(ApplicationDbContext context) : base(context) { }
    }
}
