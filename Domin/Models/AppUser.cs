using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Domin.Models
{
    public class AppUser:IdentityUser
    {
        [Required(ErrorMessage = "Full Name is required")]

        [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters")]
        public string FullName { get; set; }

        public string? Image { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        [StringLength(50, ErrorMessage = "City cannot exceed 50 characters")]
        public string City { get; set; } = string.Empty;

        [StringLength(10, ErrorMessage = "Postal Code cannot exceed 10 characters")]
        public string PostalCode { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string Address { get; set; } = string.Empty;

        // Navigation Properties
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

        public List<UserFavorite> Favorites { get; set; }
        public Cart Cart { get; set; }
    }
}
