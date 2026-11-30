using System.Threading.Tasks;
using AspNetCoreGeneratedDocument;
using infrastructure.Service;
using infrastructure.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BooksApp.Controllers
{
    //[Authorize(Roles = "Admin,User")]
    public class BooksController : Controller
    {
        private readonly IBook _bookService;
        private readonly ICategory _categoryService;
        private readonly IPublisher _publisherService;
        private readonly IAuthor _authorService;
        public BooksController(IBook bookService, ICategory categoryService, IPublisher publisherService, IAuthor authorService)
        {
            _bookService = bookService;
            _authorService = authorService;
            _publisherService = publisherService;
            _categoryService = categoryService;
        }
        public async Task<IActionResult> Index(BookListVM model, string? search)
        {
            if (model == null)
                model = new BookListVM();

            if (!string.IsNullOrEmpty(search) && string.IsNullOrEmpty(model.SearchTerm))
            {
                model.SearchTerm = search;
            }

            model.PageNumber = model.PageNumber <= 0 ? 1 : model.PageNumber;
            model.PageSize = model.PageSize <= 0 ? 12 : model.PageSize;

            var result = await _bookService.GetBooksAsync(model);

            // Load categories and publishers for filter dropdowns
            ViewBag.Categories = await GetCategorySelectList();
            ViewBag.Publishers = await GetPublisherSelectList();
            ViewBag.Authors = await GetAuthorSelectList();

            return View(result);
        }
        public async Task<IActionResult> BookDetails(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null)
                return NotFound();

            var model = new BookDetailsViewModel
            {
                Book = book,
                SimilarBooks = await _bookService.GetSimilarBooksAsync(id)
            };

            return View(model);
        }

        public async Task<IActionResult> BestSellers()
        {
            var books = await _bookService.GetBestSellersAsync();
            ViewBag.Categories = await _categoryService.GetActiveCategoriesAsync();
            return View("BestSellers", books);
        }

        public async Task<IActionResult> NewBooks()
        {
            var books = await _bookService.GetNewBooksAsync();
            ViewBag.Categories = await _categoryService.GetActiveCategoriesAsync();
            return View("NewBooks", books);
        }

        public async Task<IActionResult> Categories()
        {
            var categories = await _categoryService.GetActiveCategoriesAsync();
            return View("Categories", categories);
        }

        public async Task<IActionResult> CategoryBooks(int id, int page = 1)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            var model = new BookListVM
            {
                CategoryId = id,
                PageNumber = page <= 0 ? 1 : page,
                PageSize = 12
            };

            var bookList = await _bookService.GetBooksAsync(model);
            ViewBag.CurrentCategory = category;

            return View("CategoryBooks", bookList);
        }

        private async Task LoadSelectLists()
        {
            ViewBag.Categories = await GetCategorySelectList();
            ViewBag.Publishers = await GetPublisherSelectList();
            ViewBag.Authors = await GetAuthorSelectList();
        }

        private async Task<SelectList> GetCategorySelectList()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return new SelectList(categories, "Id", "Name");
        }

        private async Task<SelectList> GetPublisherSelectList()
        {
            var publishers = await _publisherService.GetAllPublishersAsync();
            return new SelectList(publishers, "Id", "Name");
        }

        private async Task<SelectList> GetAuthorSelectList()
        {
            var authors = await _authorService.GetAllAuthorsAsync();
            return new SelectList(authors, "Id", "Name");
        }
    }
}
