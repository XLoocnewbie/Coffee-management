using CoffeeManagement.Core.Repositories.Interfaces;
using CoffeeManagement.Core.Models;
using System.Collections.Generic;

namespace CoffeeManagement.Core.Repositories.Interfaces
{
    public interface IChiTietHoaDonRepository : IRepository<ChiTietHoaDon>
    {
        IEnumerable<ChiTietHoaDon> GetByHoaDonId(int hoaDonId);
    }
}
