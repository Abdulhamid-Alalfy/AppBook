using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace Domin.Models
{
    public enum OrderStatus
    {
        [Display(Name = "Pending")]
        Pending = 1,      
        [Display(Name = "Processing")]
        Processing = 2,   
        [Display(Name = "Shipped")]
        Shipped = 3,      
        [Display(Name = "Delivered")]
        Delivered = 4,    
        [Display(Name = "Cancelled")]
        Cancelled = 5     
    }

    public enum PaymentMethod
    {
        [Display(Name = "Cash on Delivery")]
        CashOnDelivery = 1,
        [Display(Name = "Credit Card (Visa / MasterCard)")]
        CreditCard = 2,
        [Display(Name = "PayPal (Coming soon)")]
        PayPal = 3
    }

    public enum PaymentStatus
    {
        Pending,
        Paid,
        Failed,
        Refunded
    }
}
