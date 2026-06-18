using System.Collections.Generic;
using System.Linq;

namespace Coffee_management.Helpers
{
    public class Cart
    {
        public List<CartItemSession> Items { get; set; } = new List<CartItemSession>();

        public void AddItem(CartItemSession item)
        {
            var existingItem = Items.FirstOrDefault(i => i.MaSP == item.MaSP && i.MaSize == item.MaSize);
            if (existingItem != null)
            {
                existingItem.SoLuong += item.SoLuong;
            }
            else
            {
                Items.Add(item);
            }
        }

        public void RemoveItem(int maSP, int? maSize)
        {
            var itemToRemove = Items.FirstOrDefault(i => i.MaSP == maSP && i.MaSize == maSize);
            if (itemToRemove != null)
            {
                Items.Remove(itemToRemove);
            }
        }

        public decimal TongTien => Items.Sum(i => i.GiaBan * i.SoLuong);
    }
}