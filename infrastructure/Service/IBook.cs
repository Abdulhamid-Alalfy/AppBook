using Domin.Models;
using infrastructure.Data;
using infrastructure.ViewModel;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using static System.Reflection.Metadata.BlobBuilder;

namespace infrastructure.Service
{
    public interface IBook
    {
        Task<BookListVM> GetBooksAsync(BookListVM model);
        Task<IEnumerable<BookVM>> GetIndexBookAsync();
        Task<BookVM> GetBookByIdAsync(int id, bool includeInactive = false);
        Task<BookCreateVM> CreateBookAsync(BookCreateVM model);
        Task<BookVM> UpdateBookAsync(BookVM model);
        Task<bool> DeleteBookAsync(int id);
        Task<List<BookVM>> GetNewBooksAsync();
        Task<List<BookVM>> GetBestSellersAsync();
        Task<List<BookVM>> GetSimilarBooksAsync(int bookId);
        Task<bool> IsBookInStockAsync(int bookId, int quantity);
        Task<bool> UpdateStockAsync(int bookId, int quantity);
        Task<List<BookVM>> SearchBooksAsync(string searchTerm);

    }

    public class BookServices : IBook
    {

        private readonly DB _context;
        private readonly IuploadImage imageService;
        private readonly IWebHostEnvironment _env;

        public BookServices(DB context, IuploadImage IM, IWebHostEnvironment env)
        {
            _context = context;
            imageService = IM;
            _env = env;
        }

        public async Task<BookCreateVM> CreateBookAsync(BookCreateVM model)
        {
            string ImageFile = await imageService.UploadImageAsync(model.ImagePath);
            var book = new Book
            {
                Title = model.Title,
                ISBN = model.ISBN,
                Price = model.Price,
                Description = model.Description,
                StockQuantity = model.StockQuantity,
                PublicationDate = model.PublicationDate,
                CategoryId = model.CategoryId,
                PublisherId = model.PublisherId,
                IsActive = model.IsActive,
                Image = ImageFile
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            if (model.SelectedAuthorIds != null && model.SelectedAuthorIds.Any())
            {
                var bookAuthors = model.SelectedAuthorIds.Select(authorId => new BookAuthor
                {
                    BookId = book.Id,
                    AuthorId = authorId
                }).ToList();

                _context.BookAuthors.AddRange(bookAuthors);
                await _context.SaveChangesAsync();
            }
            return model;
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return false;
            book.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<BookVM>> GetBestSellersAsync()
        {
            var books = await _context.Books.AsNoTracking()
                 .Include(b => b.Category)
                 .Include(b => b.publisher)
                 .Include(b => b.BookAuthors)
                     .ThenInclude(ba => ba.Author)
                 .Include(b => b.OrderItems)
                 .Where(b => b.IsActive && b.OrderItems.Any(oi => oi.Order.Status != OrderStatus.Cancelled && oi.Quantity > 0))
                 .OrderByDescending(b => b.OrderItems
                     .Where(oi => oi.Order.Status != OrderStatus.Cancelled)
                     .Sum(oi => (int?)oi.Quantity) ?? 0)
                 .Take(10)
                 .ToListAsync();

            return books.Select(b => new BookVM
            {
                Id = b.Id,
                Title = b.Title,
                ISBN = b.ISBN,
                Price = b.Price,
                Image=b.Image,
                Description = b.Description,
                StockQuantity = b.StockQuantity,
                PublicationDate = b.PublicationDate,
                CategoryName = b.Category?.Name,
                PublisherName = b.publisher?.Name,
                Authors = b.BookAuthors?.Select(ba => new AuthorVM
                {
                    Id = ba.Author.Id,
                    Name = ba.Author.Name
                }).ToList() ?? new List<AuthorVM>()
            }).ToList();
        }

        public async Task<BookVM> GetBookByIdAsync(int id, bool includeInactive = false)
        {
            var query = _context.Books.AsNoTracking()
                .Include(b => b.Category)
                .Include(b => b.publisher)
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author);

            var book = await (includeInactive
                ? query.FirstOrDefaultAsync(b => b.Id == id)
                : query.FirstOrDefaultAsync(b => b.Id == id && b.IsActive));

            if (book == null)
                return null;

            return new BookVM
            {
                Id = book.Id,
                Title = book.Title,
                ISBN = book.ISBN,
                Price = book.Price,
                Description = book.Description,
                StockQuantity = book.StockQuantity,
                PublicationDate = book.PublicationDate,
                IsActive = book.IsActive,
                CategoryId = book.CategoryId,
                Image=book.Image,
                CategoryName = book.Category?.Name,
                PublisherId = book.PublisherId,
                PublisherName = book.publisher?.Name,
                Authors = book.BookAuthors?.Select(ba => new AuthorVM
                {
                    Id = ba.Author.Id,
                    Name = ba.Author.Name
                }).ToList() ?? new List<AuthorVM>()
            };
        }

        public async Task<BookListVM> GetBooksAsync(BookListVM model)
        {
            var query = _context.Books.AsNoTracking()
                 .Include(b => b.Category)
                 .Include(b => b.publisher)
                 .Include(b => b.BookAuthors)
                     .ThenInclude(ba => ba.Author)
                 .Where(b => b.IsActive);


            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                var term = model.SearchTerm.Trim();
                query = query.Where(b =>
                    b.Title.Contains(term) ||
                    b.ISBN.Contains(term) ||
                    b.publisher.Name.Contains(term) ||
                    b.BookAuthors.Any(ba => ba.Author.Name.Contains(term)));
            }

            if (model.CategoryId.HasValue)
            {
                query = query.Where(b => b.CategoryId == model.CategoryId.Value);
            }

            if (model.PublisherId.HasValue)
            {
                query = query.Where(b => b.PublisherId == model.PublisherId.Value);
            }

            if (model.AuthorId.HasValue)
            {
                query = query.Where(b => b.BookAuthors.Any(ba => ba.AuthorId == model.AuthorId.Value));
            }

            if (model.MinPrice.HasValue)
            {
                query = query.Where(b => b.Price >= model.MinPrice.Value);
            }

            if (model.MaxPrice.HasValue)
            {
                query = query.Where(b => b.Price <= model.MaxPrice.Value);
            }

            var sortOrder = model.SortOrder?.Trim();
            var descending = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);
            query = model.SortBy?.Trim().ToLowerInvariant() switch
            {
                "title" => descending ? query.OrderByDescending(b => b.Title) : query.OrderBy(b => b.Title),
                "price" => descending ? query.OrderByDescending(b => b.Price) : query.OrderBy(b => b.Price),
                "date" or "publicationdate" => descending ? query.OrderByDescending(b => b.PublicationDate) : query.OrderBy(b => b.PublicationDate),
                "createdat" => descending ? query.OrderByDescending(b => b.CreatedAt) : query.OrderBy(b => b.CreatedAt),
                _ => query.OrderBy(b => b.Title)
            };


            model.TotalCount = await query.CountAsync();


            var books = await query
                .Skip((model.PageNumber - 1) * model.PageSize)
                .Take(model.PageSize)
                .ToListAsync();

            model.Books = books.Select(b => new BookVM
            {
                Id = b.Id,
                Title = b.Title,
                ISBN = b.ISBN,
                Price = b.Price,
                Description = b.Description,
                StockQuantity = b.StockQuantity,
                PublicationDate = b.PublicationDate,
                IsActive = b.IsActive,
                CategoryId = b.CategoryId,
                CategoryName = b.Category?.Name,
                PublisherId = b.PublisherId,
                Image=b.Image,
                PublisherName = b.publisher?.Name,
                Authors = b.BookAuthors?.Select(ba => new AuthorVM
                {
                    Id = ba.Author.Id,
                    Name = ba.Author.Name
                }).ToList() ?? new List<AuthorVM>(),
            }).ToList();

            return model;
        }

        public async Task<IEnumerable<BookVM>> GetIndexBookAsync()
        {
            return await _context.Books
               .AsNoTracking()
               .Where(b => b.IsActive)
               .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
               .Include(b => b.Category)
               .Include(b => b.publisher)
               .Select(b => new BookVM
               {
                   Id = b.Id,
                   Title = b.Title,
                   ISBN = b.ISBN,
                   Price = b.Price,
                   Description = b.Description,
                   StockQuantity = b.StockQuantity,
                   PublicationDate = b.PublicationDate,
                   CategoryName = b.Category.Name,
                   Image=b.Image,
                   PublisherName = b.publisher.Name,
                   Authors = b.BookAuthors
                                         .Select(ba => new AuthorVM { Id = ba.Author.Id, Name = ba.Author.Name })
                                         .ToList()
               })
               .ToListAsync();
        }

        public async Task<List<BookVM>> GetNewBooksAsync()
        {
            var books = await _context.Books.AsNoTracking()
                 .Include(b => b.Category)
                 .Include(b => b.publisher)
                 .Include(b => b.BookAuthors)
                     .ThenInclude(ba => ba.Author)
                 .Where(b => b.IsActive)
                 .OrderByDescending(b => b.CreatedAt)
                 .Take(10)
                 .ToListAsync();

            return books.Select(b => new BookVM
            {
                Id = b.Id,
                Title = b.Title,
                ISBN = b.ISBN,
                Price = b.Price,
                Description = b.Description,
                StockQuantity = b.StockQuantity,
                PublicationDate = b.PublicationDate,
                CategoryName = b.Category?.Name,
                Image = b.Image,
                PublisherName = b.publisher?.Name,
                Authors = b.BookAuthors?.Select(ba => new AuthorVM
                {
                    Id = ba.Author.Id,
                    Name = ba.Author.Name
                }).ToList() ?? new List<AuthorVM>()
            }).ToList();
        }

        public async Task<List<BookVM>> GetSimilarBooksAsync(int bookId)
        {
            // 1. جلب الكتاب الأصلي مع الـ BookAuthors
            var book = await _context.Books
                .AsNoTracking()
                .Include(b => b.BookAuthors)
                .FirstOrDefaultAsync(b => b.Id == bookId);

            if (book == null)
                return new List<BookVM>();

            // 2. استخراج قائمة AuthorIds
            var authorIds = book.BookAuthors
                                .Select(ba => ba.AuthorId)
                                .ToList();

            // 3. البحث عن الكتب المماثلة
            var similarBooks = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.publisher)
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .Where(b =>
                    b.IsActive
                    && b.Id != bookId
                    && (
                        b.CategoryId == book.CategoryId
                        || b.BookAuthors.Any(ba => authorIds.Contains(ba.AuthorId))
                       )
                )
                .Take(5)
                .ToListAsync();

            // 4. تحويل النتائج إلى ViewModel
            return similarBooks.Select(b => new BookVM
            {
                Id = b.Id,
                Title = b.Title,
                ISBN = b.ISBN,
                Price = b.Price,
                Description = b.Description,
                StockQuantity = b.StockQuantity,
                PublicationDate = b.PublicationDate,
                CategoryName = b.Category?.Name,
                PublisherName = b.publisher?.Name,
                Authors = b.BookAuthors?
                            .Select(ba => new AuthorVM
                            {
                                Id = ba.Author.Id,
                                Name = ba.Author.Name
                            })
                            .ToList()
                          ?? new List<AuthorVM>()
            }).ToList();
        }

        public async Task<bool> IsBookInStockAsync(int bookId, int quantity)
        {
            if (quantity <= 0)
                return false;

            var book = await _context.Books.FindAsync(bookId);
            return book != null && book.IsActive && book.StockQuantity >= quantity;
        }

        public async Task<List<BookVM>> SearchBooksAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return new List<BookVM>();

            var books = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.publisher)
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .Where(b => b.IsActive &&
                           (b.Title.Contains(searchTerm) ||
                            b.Description.Contains(searchTerm) ||
                            b.ISBN.Contains(searchTerm) ||
                            b.BookAuthors.Any(ba => ba.Author.Name.Contains(searchTerm)) ||
                            b.Category.Name.Contains(searchTerm)))
                .OrderBy(b => b.Title)
                .ToListAsync();

            return books.Select(b => new BookVM
            {
                Id = b.Id,
                Title = b.Title,
                ISBN = b.ISBN,
                Price = b.Price,
                Description = b.Description,
                StockQuantity = b.StockQuantity,
                PublicationDate = b.PublicationDate,
                CategoryName = b.Category?.Name,
                PublisherName = b.publisher?.Name,
                Authors = b.BookAuthors?.Select(ba => new AuthorVM
                {
                    Id = ba.Author.Id,
                    Name = ba.Author.Name
                }).ToList() ?? new List<AuthorVM>()
            }).ToList();
        }



        public async Task<BookVM> UpdateBookAsync(BookVM model)
        {
            var book = await _context.Books
                .Include(b => b.BookAuthors)
                .FirstOrDefaultAsync(b => b.Id == model.Id);

            if (book == null)
                return null;
            if (model.ImagePath != null)
            {
                if (!string.IsNullOrEmpty(book.Image))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, book.Image.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                book.Image =await imageService.UploadImageAsync(model.ImagePath);
            }
            book.Title = model.Title;
            book.ISBN = model.ISBN;
            book.Price = model.Price;
            book.Description = model.Description;
            book.StockQuantity = model.StockQuantity;
            book.PublicationDate = model.PublicationDate;
            book.CategoryId = model.CategoryId;
            book.PublisherId = model.PublisherId;
            book.IsActive = model.IsActive;

            if (model.SelectedAuthorIds != null)
            {
                _context.BookAuthors.RemoveRange(book.BookAuthors);

                var bookAuthors = model.SelectedAuthorIds.Select(authorId => new BookAuthor
                {
                    BookId = book.Id,
                    AuthorId = authorId
                }).ToList();

                _context.BookAuthors.AddRange(bookAuthors);
            }

            await _context.SaveChangesAsync();
            return await GetBookByIdAsync(book.Id, includeInactive: true);
        }

        public async Task<bool> UpdateStockAsync(int bookId, int quantity)
        {
            if (quantity < 0)
                return false;

            var book = await _context.Books.FindAsync(bookId);
            if (book == null || !book.IsActive)
                return false;

            if (quantity < 0)
                return false;

            book.StockQuantity = quantity;
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
