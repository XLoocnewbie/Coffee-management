using CoffeeManagement.Core.Data;
using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Repositories.Interfaces;

namespace CoffeeManagement.Core.Repositories.Implementations
{
    public class KhoRepository : Repository<Kho>, IKhoRepository
    {
        public KhoRepository(ApplicationDbContext context) : base(context) { }
    }
}
