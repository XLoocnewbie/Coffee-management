using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManagement.Core.Models
{
    public class GioHang
    {
        [Key]
        public int GioHangId { get; set; }

        [Required(ErrorMessage = "Giỏ hàng cần liên kết với người dùng")]
        [ForeignKey(nameof(ApplicationUser))]
        public string ApplicationUserId { get; set; }  // FK đến ApplicationUser.Id

        public virtual ApplicationUser? ApplicationUser { get; set; }

        public List<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
