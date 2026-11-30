using System.ComponentModel.DataAnnotations;

namespace infrastructure.ViewModel
{
    public class CartVM
    {
        public int CartId { get; set; }
        public List<CartItemViewModel> CartItems { get; set; } = new List<CartItemViewModel>();

        public decimal TotalAmount => CartItems.Sum(item => item.SubTotal);
        public int TotalItems => CartItems.Sum(item => item.Quantity);
        public bool IsEmpty => !CartItems.Any();

        // Shipping Information
        private decimal? _shippingCost;
        public decimal ShippingCost
        {
            get => _shippingCost ?? ((TotalAmount >= 200m || IsEmpty) ? 0.00m : 25.00m);
            set => _shippingCost = value;
        }
        public decimal FinalTotal => TotalAmount + ShippingCost;
    }

    public class CartItemViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Book ID is required")]
        [Display(Name = "Book ID")]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Book name is required")]
        [MaxLength(200, ErrorMessage = "Book name cannot exceed 200 characters")]
        [Display(Name = "Book Name")]
        public string BookName { get; set; } = string.Empty;

        [Display(Name = "Book Image URL")]
        [Url(ErrorMessage = "Invalid URL format")]
        public string BookImageUrl { get; set; } = string.Empty;

        [Required(ErrorMessage = "Book price is required")]
        [Range(0.01, 9999.99, ErrorMessage = "Book price must be between 0.01 and 9999.99")]
        [Display(Name = "Book Price")]
        public decimal BookPrice { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        [Display(Name = "Quantity")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Available stock is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Available stock cannot be negative")]
        [Display(Name = "Available Stock")]
        public int AvailableStock { get; set; }

        [Display(Name = "Sub Total")]
        public decimal SubTotal => Quantity * BookPrice;

        [Display(Name = "Is Available")]
        public bool IsAvailable => AvailableStock > 0;
    }

    public class AddToCartVM
    {
        [Required]
        public int BookId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "الكمية يجب أن تكون أكبر من الصفر")]
        [Display(Name = "الكمية")]
        public int Quantity { get; set; } = 1;
    }
}
