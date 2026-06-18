using CoffeeManagement.Core.Data;
using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Repositories.Interfaces;

namespace CoffeeManagement.Core.Repositories.Implementations
{
    public class NguyenLieuRepository : Repository<NguyenLieu>, INguyenLieuRepository
    {
        public NguyenLieuRepository(ApplicationDbContext context) : base(context) { }
    }
}
