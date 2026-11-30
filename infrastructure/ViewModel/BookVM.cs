using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace infrastructure.ViewModel
{
    public class BookCreateVM
    {

        [Required(ErrorMessage = "Title is required")]
        [Display(Name = "Title")]
        public string Title { get; set; }

        [Required(ErrorMessage = "ISBN is required")]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Display(Name = "Price")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero")]
        public decimal Price { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Stock quantity is required")]
        [Display(Name = "Stock Quantity")]
        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity must be zero or greater")]
        public int StockQuantity { get; set; }

        [Display(Name = "Publication Date")]
        [DataType(DataType.Date)]
        public DateTime PublicationDate { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "Category is required")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Publisher is required")]
        [Display(Name = "Publisher")]
        public int PublisherId { get; set; }

        [Display(Name = "Authors")]
        public List<int> SelectedAuthorIds { get; set; } = new List<int>();

        [Display(Name = "Image URL")]
        public string? Image { get; set; }

        [Display(Name = "Upload Image")]
        public IFormFile? ImagePath { get; set; }

    }

    public class BookVM {


        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        [Display(Name = "Book Title")]
        public string Title { get; set; }

        [Required(ErrorMessage = "ISBN is required")]
        [StringLength(13, ErrorMessage = "ISBN cannot exceed 13 characters")]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 9999999.99, ErrorMessage = "Price must be between 0.01 and 9999999.99")]
        [Display(Name = "Price")]
        public decimal Price { get; set; }

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Stock quantity is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity must be 0 or greater")]
        [Display(Name = "Stock Quantity")]
        public int StockQuantity { get; set; }

        [Required(ErrorMessage = "Publication date is required")]
        [Display(Name = "Publication Date")]
        [DataType(DataType.Date)]
        public DateTime PublicationDate { get; set; }

        [Display(Name = "Image URL")]
        public string? Image { get; set; }
        public IFormFile? ImagePath { get; set; }
        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "Category is required")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Display(Name = "Category")]
        public string CategoryName { get; set; }

        [Required(ErrorMessage = "Publisher is required")]
        [Display(Name = "Publisher")]
        public int PublisherId { get; set; }

        [Display(Name = "Publisher")]
        public string PublisherName { get; set; }

        [Display(Name = "Authors")]
        public List<AuthorVM> Authors { get; set; } = new List<AuthorVM>();

        [Display(Name = "Select Authors")]
        public List<int> SelectedAuthorIds { get; set; } = new List<int>();

    

        [Display(Name = "Similar Books")]
        public List<BookVM> SimilarBooks { get; set; } = new List<BookVM>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class BookListVM {

        public List<BookVM> Books { get; set; } = new List<BookVM>();
        public BookVM Book { get; set; }
        public List<BookVM> BestSellers { get; set; } = new List<BookVM>();
        public List<BookVM> FeaturedBooks { get; set; } = new List<BookVM>();
        public List<BookVM> NewBooks { get; set; } = new List<BookVM>();
        // Pagination properties
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;

        // Filter properties
        [Display(Name = "Search")]
        public string SearchTerm { get; set; }

        [Display(Name = "Category")]
        public int? CategoryId { get; set; }

        [Display(Name = "Publisher")]
        public int? PublisherId { get; set; }

        [Display(Name = "Author")]
        public int? AuthorId { get; set; }

        [Display(Name = "Min Price")]
        [Range(0, double.MaxValue, ErrorMessage = "Min price must be 0 or greater")]
        public decimal? MinPrice { get; set; }

        [Display(Name = "Max Price")]
        [Range(0, double.MaxValue, ErrorMessage = "Max price must be 0 or greater")]
        public decimal? MaxPrice { get; set; }

        public string? Image { get; set; }
        // Sorting properties
        [Display(Name = "Sort By")]
        public string SortBy { get; set; } = "title";

        [Display(Name = "Sort Order")]
        public string SortOrder { get; set; } = "asc";
        public List<string> Authors { get; set; } = new List<string>();


        // Helper method for pagination
        public List<int> GetPageNumbers()
        {
            var pages = new List<int>();
            var startPage = Math.Max(1, PageNumber - 2);
            var endPage = Math.Min(TotalPages, PageNumber + 2);

            for (int i = startPage; i <= endPage; i++)
            {
                pages.Add(i);
            }

            return pages;
        }
    }

    public class BookDetailsViewModel
    {
        // الكتاب نفسه
        public BookVM Book { get; set; }

        // قائمة الكتب المشابهة
        public List<BookVM> SimilarBooks { get; set; } = new List<BookVM>();
    }
}
