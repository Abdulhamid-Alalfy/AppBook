using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domin.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace infrastructure.ViewModel
{
    public class OrderVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Order number is required")]
        [MaxLength(50, ErrorMessage = "Order number cannot exceed 50 characters")]
        [Display(Name = "Order Number")]
        public string OrderNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Total amount is required")]
        [Range(0.01, 999999.99, ErrorMessage = "Total amount must be greater than 0")]
        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        [Required(ErrorMessage = "Order status is required")]
        [Display(Name = "Order Status")]
        public OrderStatus Status { get; set; }

        [Required(ErrorMessage = "Order date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Order Date")]
        public DateTime OrderDate { get; set; }

        [Required(ErrorMessage = "Shipping address is required")]
        [MaxLength(200, ErrorMessage = "Shipping address cannot exceed 200 characters")]
        [Display(Name = "Shipping Address")]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Shipping city is required")]
        [MaxLength(100, ErrorMessage = "Shipping city cannot exceed 100 characters")]
        [Display(Name = "Shipping City")]
        public string ShippingCity { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number format")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        [Display(Name = "Order Notes")]
        public string Notes { get; set; } = string.Empty;

        [Display(Name = "Payment Method")]
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.CashOnDelivery;

        public List<OrderItemVM> OrderItems { get; set; } = new List<OrderItemVM>();

        public string StatusText => Status switch
        {
            OrderStatus.Pending => "Pending",
            OrderStatus.Processing => "Processing",
            OrderStatus.Shipped => "Shipped",
            OrderStatus.Delivered => "Delivered",
            OrderStatus.Cancelled => "Cancelled",
            _ => "Unknown"
        };

        public string StatusColor => Status switch
        {
            OrderStatus.Pending => "warning",
            OrderStatus.Processing => "info",
            OrderStatus.Shipped => "primary",
            OrderStatus.Delivered => "success",
            OrderStatus.Cancelled => "danger",
            _ => "secondary"
        };
    }

    public class OrderItemVM
    {
        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string BookAuthor { get; set; } = string.Empty;
        public string BookImageUrl { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal SubTotal { get; set; }
    }

    public class UserOrdersVM
    {
        public List<OrderVM> Orders { get; set; } = new List<OrderVM>();
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalOrders { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalOrders / PageSize);

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }

    public class CheckOutVM
    {
        [ValidateNever]
        public CartVM Cart { get; set; } = new CartVM();

        // Shipping Information
        [Required(ErrorMessage = "Shipping address is required")]
        [Display(Name = "Shipping Address")]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required")]
        [Display(Name = "City")]
        public string ShippingCity { get; set; } = string.Empty;

        [Required(ErrorMessage = "Postal code is required")]
        [Display(Name = "Postal Code")]
        public string ShippingPostalCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Display(Name = "Phone Number")]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Display(Name = "Notes")]
        public string Notes { get; set; } = string.Empty;

        // Payment Information
        [Display(Name = "Payment Method")]
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.CashOnDelivery;
    }

    public class CreditCardPaymentVM
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "اسم صاحب البطاقة مطلوب")]
        [Display(Name = "Cardholder Name")]
        public string CardHolderName { get; set; } = string.Empty;

        [Required(ErrorMessage = "رقم البطاقة مطلوب")]
        [RegularExpression(@"^(\d{4}[- ]?){3}\d{4}$", ErrorMessage = "يرجى إدخال رقم بطاقة صالح مكون من 16 رقم")]
        [Display(Name = "Card Number")]
        public string CardNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "تاريخ الانتهاء مطلوب")]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/?([0-9]{2})$", ErrorMessage = "صيغة التاريخ غير صحيحة (MM/YY)")]
        [Display(Name = "Expiration Date")]
        public string ExpiryDate { get; set; } = string.Empty;

        [Required(ErrorMessage = "رمز الأمان CVV مطلوب")]
        [RegularExpression(@"^[0-9]{3,4}$", ErrorMessage = "رمز CVV يجب أن يتكون من 3 أو 4 أرقام")]
        [Display(Name = "CVV")]
        public string CVV { get; set; } = string.Empty;
    }
}
