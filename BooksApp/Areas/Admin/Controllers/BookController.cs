using System.Threading.Tasks;
using Domin.Models;
using infrastructure.Service;
using infrastructure.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;

namespace BooksApp.Areas.Admin.Controllers
{
     [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BookController : Controller
    {
        private readonly IBook _bookService;
        private readonly ICategory _categoryService;
        private readonly IPublisher _publisherService;
        private readonly IAuthor _authorService;
        public BookController(IBook bookService, ICategory categoryService, IPublisher publisherService, IAuthor authorService)
        {
            _bookService=bookService;
            _authorService=authorService;
            _publisherService=publisherService;
            _categoryService=categoryService;
        }
        public async Task<IActionResult> Index(BookListVM model)
        {
            if (model == null)
                model = new BookListVM();

            model.PageNumber = model.PageNumber <= 0 ? 1 : model.PageNumber;
            model.PageSize = model.PageSize <= 0 ? 12 : model.PageSize;

            var result = await _bookService.GetBooksAsync(model);

            // Load categories and publishers for filter dropdowns
            ViewBag.Categories = await GetCategorySelectList();
            ViewBag.Publishers = await GetPublisherSelectList();
            ViewBag.Authors = await GetAuthorSelectList();

            return View(result);
        }

        public async Task<IActionResult> Create()
        {
            var model = new BookCreateVM();
            await LoadSelectLists();
            return View(model);
        }

        // POST: Book/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookCreateVM model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _bookService.CreateBookAsync(model);
                    if (result != null)
                    {
                        TempData["Success"] = "Book created successfully.";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError("", "Failed to create book.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"An error occurred: {ex.Message}");
                }
            }

            await LoadSelectLists();
            return View(model);
        }

        // GET: Book/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id, includeInactive: true);
            if (book == null)
            {
                return NotFound();
            }

            book.SelectedAuthorIds = book.Authors?.Select(a => a.Id).ToList() ?? new List<int>();
            await LoadSelectLists();
            return View(book);
        }

        // POST: Book/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BookVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            // Image is optional on edit — keep existing if not uploaded
            ModelState.Remove(nameof(model.ImagePath));

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _bookService.UpdateBookAsync(model);
                    if (result != null)
                    {
                        TempData["Success"] = "Book updated successfully.";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError("", "Book not found.");
                    }
                }
                catch (Exception ex)

                {
                    await LoadSelectLists();
                    ModelState.AddModelError("", $"An error occurred: {ex.Message}");
                }
            }

            await LoadSelectLists();
            return View(model);
        }

        // GET: Book/Delete/5
 
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id, includeInactive: true);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // POST: Book/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
   
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var result = await _bookService.DeleteBookAsync(id);
                if (result)
                {
                    TempData["Success"] = "Book deleted successfully.";
                }
                else
                {
                    TempData["Error"] = "Failed to delete book.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        
        // GET: Book/NewBooks
        public IActionResult NewBooks()
        {
            return RedirectToAction("NewBooks", "Books", new { area = "" });
        }

        // GET: Book/BestSellers
        public IActionResult BestSellers()
        {
            return RedirectToAction("BestSellers", "Books", new { area = "" });
        }

        // GET: Book/Search
        public IActionResult Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return RedirectToAction("Index", "Books", new { area = "" });
            }

            return RedirectToAction("Index", "Books", new { area = "", search = searchTerm });
        }

        // AJAX: Check stock availability
        [HttpPost]
        public async Task<IActionResult> CheckStock(int bookId, int quantity)
        {
            var isAvailable = await _bookService.IsBookInStockAsync(bookId, quantity);
            return Json(new { isAvailable });
        }

        // AJAX: Update stock (Admin only)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStock(int bookId, int quantity)
        {
            if (quantity < 0)
                return BadRequest(new { success = false, message = "Stock quantity cannot be negative." });

            var success = await _bookService.UpdateStockAsync(bookId, quantity);
            return Json(new { success });
        }

        // AJAX: Get similar books
        [HttpGet]
        public async Task<IActionResult> GetSimilarBooks(int bookId)
        {
            var books = await _bookService.GetSimilarBooksAsync(bookId);
            return PartialView("_SimilarBooksPartial", books);
        }

        [HttpGet]
        public async Task<IActionResult> AutoCompleteSearch(string term)
        {
            if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
            {
                return Json(new List<object>());
            }

            var books = await _bookService.SearchBooksAsync(term);
            var suggestions = books.Take(10).Select(b => new
            {
                id = b.Id,
                title = b.Title,
                authors = string.Join(", ", b.Authors.Select(a => a.Name)),
                price = b.Price,
            });

            return Json(suggestions);
        }

        // API: Get book by ID (for AJAX calls)
        [HttpGet]
        public async Task<IActionResult> GetBookById(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            return Json(book);
        }

        // Filter books by category
        public async Task<IActionResult> ByCategory(int categoryId, int page = 1)
        {
            var model = new BookListVM
            {
                CategoryId = categoryId,
                PageNumber = page,
                PageSize = 12
            };

            var result = await _bookService.GetBooksAsync(model);
            ViewBag.Categories = await GetCategorySelectList();
            ViewBag.Publishers = await GetPublisherSelectList();

            return View("Index", result);
        }

        // Filter books by publisher
        public async Task<IActionResult> ByPublisher(int publisherId, int page = 1)
        {
            var model = new BookListVM
            {
                PublisherId = publisherId,
                PageNumber = page,
                PageSize = 12
            };

            var result = await _bookService.GetBooksAsync(model);
            ViewBag.Categories = await GetCategorySelectList();
            ViewBag.Publishers = await GetPublisherSelectList();

            return View("Index", result);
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
