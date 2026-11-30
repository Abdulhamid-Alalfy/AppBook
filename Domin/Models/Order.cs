using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domin.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public AppUser User { get; set; } = null!;

        [Display(Name = "رقم الطلب")]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "المجموع الكلي")]
        public decimal TotalAmount { get; set; }

        [Required]
        [Display(Name = "حالة الطلب")]
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        [Display(Name = "تاريخ الطلب")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Display(Name = "عنوان التسليم")]
        public string ShippingAddress { get; set; } = string.Empty;

        [Display(Name = "المدينة")]
        public string ShippingCity { get; set; } = string.Empty;

        [Display(Name = "الرمز البريدي")]
        public string ShippingPostalCode { get; set; } = string.Empty;

        [Display(Name = "رقم الهاتف")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Display(Name = "ملاحظات")]
        public string Notes { get; set; } = string.Empty;

        [Display(Name = "طريقة الدفع")]
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.CashOnDelivery;

        // Navigation Properties
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
