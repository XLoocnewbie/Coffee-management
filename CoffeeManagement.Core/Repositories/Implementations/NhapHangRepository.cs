using CoffeeManagement.Core.Data;
using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Repositories.Interfaces;

namespace CoffeeManagement.Core.Repositories.Implementations
{
    public class NhapHangRepository : Repository<NhapHang>, INhapHangRepository
    {
        public NhapHangRepository(ApplicationDbContext context) : base(context) { }
    }
}
