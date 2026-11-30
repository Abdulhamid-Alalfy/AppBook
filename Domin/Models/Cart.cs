using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domin.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public AppUser User { get; set; }

        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

        public decimal TotalAmount => CartItems.Sum(item => item.Quantity * item.Book.Price);
        public int TotalItems => CartItems.Sum(CartItem => CartItem.Quantity);
    }
}
