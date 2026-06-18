using CoffeeManagement.Core.Models;

namespace CoffeeManagement.Core.Repositories.Interfaces
{
    public interface ISanPhamRepository
    {
        Task<IEnumerable<SanPham>> GetAllAsync();
        Task<SanPham?> GetByIdAsync(int id);
        Task AddAsync(SanPham sanPham);

        // Thêm các phương thức mới
        IEnumerable<LoaiSanPham> GetLoaiSanPhams();
        IEnumerable<NguyenLieu> GetNguyenLieus();
    }
}