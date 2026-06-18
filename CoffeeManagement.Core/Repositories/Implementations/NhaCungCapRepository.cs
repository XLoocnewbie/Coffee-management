using CoffeeManagement.Core.Data;
using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Repositories.Interfaces;

namespace CoffeeManagement.Core.Repositories.Implementations
{
    public class NhaCungCapRepository : Repository<NhaCungCap>, INhaCungCapRepository
    {
        public NhaCungCapRepository(ApplicationDbContext context) : base(context) { }
    }
}
