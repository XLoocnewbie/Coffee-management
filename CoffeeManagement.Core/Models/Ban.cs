using System.ComponentModel.DataAnnotations;

namespace CoffeeManagement.Core.Models
{
    public class Ban
    {
        [Key]
        public int MaBan { get; set; }
        public int SoBan { get; set; }
        public bool TrangThai { get; set; } = true;

        // Liên kết với DatBans
        public virtual ICollection<DatBan> DatBans { get; set; } = new List<DatBan>();
    }


}
