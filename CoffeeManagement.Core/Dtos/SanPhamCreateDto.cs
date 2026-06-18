using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;


namespace CoffeeManagement.Core.Dtos
{
    public class SanPhamCreateDto
    {
        [Required]
        public string TenSP { get; set; }

        [Required]
        public int MaLoaiSP { get; set; }

        [Required]
        public decimal GiaBan { get; set; }

        [Required]
        public string DVT { get; set; }

        public IFormFile UploadedImage { get; set; }
    }
}
