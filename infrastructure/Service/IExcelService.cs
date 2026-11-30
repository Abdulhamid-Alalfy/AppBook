using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Domin.Models;
using infrastructure.Data;
using infrastructure.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace infrastructure.Service
{
    public interface IExcelService
    {
        Task<byte[]> ExportSalesReportAsync(DateTime? fromDate = null, DateTime? toDate = null);
        Task<byte[]> ExportInventoryReportAsync();
        Task<byte[]> GenerateBookImportTemplateAsync();
        Task<BookImportResultVM> ImportBooksFromExcelAsync(Stream fileStream);
    }

    public class ExcelService : IExcelService
    {
        private readonly DB _context;

        public ExcelService(DB context)
        {
            _context = context;
        }

        public async Task<byte[]> ExportSalesReportAsync(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .AsQueryable();

            if (fromDate.HasValue)
                query = query.Where(o => o.OrderDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(o => o.OrderDate <= toDate.Value);

            var orders = await query.OrderByDescending(o => o.OrderDate).ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Sales Report");

            // Title Header
            worksheet.Cell(1, 1).Value = "BookVerse - Sales & Orders Report";
            worksheet.Range(1, 1, 1, 8).Merge();
            worksheet.Cell(1, 1).Style.Font.Bold = true;
            worksheet.Cell(1, 1).Style.Font.FontSize = 16;
            worksheet.Cell(1, 1).Style.Font.FontColor = XLColor.White;
            worksheet.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#1E3A8A");
            worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Row(1).Height = 35;

            // Report Meta
            worksheet.Cell(2, 1).Value = $"Generated On: {DateTime.Now:yyyy-MM-dd HH:mm} | Total Orders: {orders.Count}";
            worksheet.Range(2, 1, 2, 8).Merge();
            worksheet.Cell(2, 1).Style.Font.Italic = true;
            worksheet.Cell(2, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#E0E7FF");
            worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Column Headers
            string[] headers = {
                "Order #", "Customer Name", "Customer Email", "Order Date",
                "Items Count", "Status", "Payment Method", "Total Amount"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(4, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#2563EB");
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }
            worksheet.Row(4).Height = 25;

            int row = 5;
            decimal totalRevenue = 0;

            foreach (var order in orders)
            {
                worksheet.Cell(row, 1).Value = order.OrderNumber;
                worksheet.Cell(row, 2).Value = order.User?.FullName ?? order.User?.UserName ?? "N/A";
                worksheet.Cell(row, 3).Value = order.User?.Email ?? "N/A";
                worksheet.Cell(row, 4).Value = order.OrderDate.ToString("yyyy-MM-dd HH:mm");
                worksheet.Cell(row, 5).Value = order.OrderItems.Sum(oi => oi.Quantity);
                worksheet.Cell(row, 6).Value = order.Status.ToString();
                worksheet.Cell(row, 7).Value = order.PaymentMethod.ToString();
                
                var amountCell = worksheet.Cell(row, 8);
                amountCell.Value = order.TotalAmount;
                amountCell.Style.NumberFormat.Format = "$#,##0.00";

                // Alternating row color
                if (row % 2 == 0)
                {
                    worksheet.Range(row, 1, row, 8).Style.Fill.BackgroundColor = XLColor.FromHtml("#F8FAFC");
                }

                // Border
                worksheet.Range(row, 1, row, 8).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Range(row, 1, row, 8).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                if (order.Status != OrderStatus.Cancelled)
                    totalRevenue += order.TotalAmount;

                row++;
            }

            // Summary Row
            worksheet.Cell(row, 1).Value = "Total Valid Revenue:";
            worksheet.Range(row, 1, row, 7).Merge();
            worksheet.Cell(row, 1).Style.Font.Bold = true;
            worksheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            worksheet.Cell(row, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#FEF08A");

            var totalCell = worksheet.Cell(row, 8);
            totalCell.Value = totalRevenue;
            totalCell.Style.Font.Bold = true;
            totalCell.Style.NumberFormat.Format = "$#,##0.00";
            totalCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#FEF08A");
            worksheet.Range(row, 1, row, 8).Style.Border.OutsideBorder = XLBorderStyleValues.Medium;

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public async Task<byte[]> ExportInventoryReportAsync()
        {
            var books = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.publisher)
                .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
                .OrderBy(b => b.StockQuantity)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Inventory Stock");

            // Title
            worksheet.Cell(1, 1).Value = "BookVerse - Books Inventory & Stock Report";
            worksheet.Range(1, 1, 1, 8).Merge();
            worksheet.Cell(1, 1).Style.Font.Bold = true;
            worksheet.Cell(1, 1).Style.Font.FontSize = 16;
            worksheet.Cell(1, 1).Style.Font.FontColor = XLColor.White;
            worksheet.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#047857");
            worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            worksheet.Row(1).Height = 35;

            // Headers
            string[] headers = {
                "Book ID", "Title", "ISBN", "Category",
                "Publisher", "Author(s)", "Price", "Stock Quantity"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(3, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#059669");
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }
            worksheet.Row(3).Height = 25;

            int row = 4;
            foreach (var book in books)
            {
                worksheet.Cell(row, 1).Value = book.Id;
                worksheet.Cell(row, 2).Value = book.Title;
                worksheet.Cell(row, 3).Value = book.ISBN;
                worksheet.Cell(row, 4).Value = book.Category?.Name ?? "Uncategorized";
                worksheet.Cell(row, 5).Value = book.publisher?.Name ?? "N/A";
                worksheet.Cell(row, 6).Value = string.Join(", ", book.BookAuthors.Select(ba => ba.Author.Name));
                
                var priceCell = worksheet.Cell(row, 7);
                priceCell.Value = book.Price;
                priceCell.Style.NumberFormat.Format = "$#,##0.00";

                var stockCell = worksheet.Cell(row, 8);
                stockCell.Value = book.StockQuantity;
                stockCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // Highlight low stock (<= 5) with soft red
                if (book.StockQuantity <= 5)
                {
                    stockCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#FEE2E2");
                    stockCell.Style.Font.FontColor = XLColor.FromHtml("#991B1B");
                    stockCell.Style.Font.Bold = true;
                }

                worksheet.Range(row, 1, row, 8).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Range(row, 1, row, 8).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public Task<byte[]> GenerateBookImportTemplateAsync()
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Books Template");

            string[] headers = {
                "Title*", "ISBN*", "Price*", "StockQuantity*",
                "CategoryName*", "PublisherName*", "AuthorName", "Description"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#4338CA");
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }
            worksheet.Row(1).Height = 28;

            // Sample Row 1
            worksheet.Cell(2, 1).Value = "Clean Code: A Handbook of Agile Software";
            worksheet.Cell(2, 2).Value = "9780132350884";
            worksheet.Cell(2, 3).Value = 42.50;
            worksheet.Cell(2, 4).Value = 15;
            worksheet.Cell(2, 5).Value = "Programming";
            worksheet.Cell(2, 6).Value = "Prentice Hall";
            worksheet.Cell(2, 7).Value = "Robert C. Martin";
            worksheet.Cell(2, 8).Value = "Even bad code can function. But if code isn't clean, it can bring a development organization to its knees.";

            // Sample Row 2
            worksheet.Cell(3, 1).Value = "The Pragmatic Programmer";
            worksheet.Cell(3, 2).Value = "9780135957059";
            worksheet.Cell(3, 3).Value = 38.00;
            worksheet.Cell(3, 4).Value = 20;
            worksheet.Cell(3, 5).Value = "Programming";
            worksheet.Cell(3, 6).Value = "Addison-Wesley";
            worksheet.Cell(3, 7).Value = "Andrew Hunt";
            worksheet.Cell(3, 8).Value = "Your journey to mastery in software development.";

            worksheet.Range(2, 1, 3, 8).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            worksheet.Range(2, 1, 3, 8).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            // Instructions note
            var noteRow = 5;
            worksheet.Cell(noteRow, 1).Value = "Instructions & Notes:";
            worksheet.Cell(noteRow, 1).Style.Font.Bold = true;
            worksheet.Cell(noteRow + 1, 1).Value = "1. Fields marked with (*) are required.";
            worksheet.Cell(noteRow + 2, 1).Value = "2. If CategoryName, PublisherName, or AuthorName do not already exist, they will be automatically created.";
            worksheet.Cell(noteRow + 3, 1).Value = "3. Price and StockQuantity must be valid numbers.";
            worksheet.Cell(noteRow + 4, 1).Value = "4. Delete sample rows before uploading if you do not want to import them.";

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return Task.FromResult(stream.ToArray());
        }

        public async Task<BookImportResultVM> ImportBooksFromExcelAsync(Stream fileStream)
        {
            var result = new BookImportResultVM();

            using var workbook = new XLWorkbook(fileStream);
            var worksheet = workbook.Worksheets.FirstOrDefault();

            if (worksheet == null)
            {
                result.Errors.Add("Excel file is empty or has no worksheets.");
                return result;
            }

            var rows = worksheet.RangeUsed()?.RowsUsed()?.Skip(1); // Skip header row
            if (rows == null || !rows.Any())
            {
                result.Errors.Add("No book rows found to import in the Excel file.");
                return result;
            }

            int rowIndex = 1;
            foreach (var row in rows)
            {
                rowIndex++;
                result.TotalRead++;

                string title = row.Cell(1).GetString().Trim();
                string isbn = row.Cell(2).GetString().Trim();
                string priceStr = row.Cell(3).GetString().Trim();
                string stockStr = row.Cell(4).GetString().Trim();
                string categoryName = row.Cell(5).GetString().Trim();
                string publisherName = row.Cell(6).GetString().Trim();
                string authorName = row.Cell(7).GetString().Trim();
                string description = row.Cell(8).GetString().Trim();

                // Skip if instructions or empty row
                if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(isbn))
                    continue;

                // Validation
                if (string.IsNullOrWhiteSpace(title))
                {
                    result.Errors.Add($"Row {rowIndex}: Title is required.");
                    result.FailedCount++;
                    continue;
                }

                if (string.IsNullOrWhiteSpace(isbn))
                {
                    result.Errors.Add($"Row {rowIndex}: ISBN is required.");
                    result.FailedCount++;
                    continue;
                }

                // Check duplicate ISBN
                bool isbnExists = await _context.Books.AnyAsync(b => b.ISBN == isbn);
                if (isbnExists)
                {
                    result.Errors.Add($"Row {rowIndex}: A book with ISBN '{isbn}' already exists.");
                    result.FailedCount++;
                    continue;
                }

                if (!decimal.TryParse(priceStr, out decimal price) || price <= 0)
                {
                    result.Errors.Add($"Row {rowIndex}: Invalid Price '{priceStr}'. Must be a positive number.");
                    result.FailedCount++;
                    continue;
                }

                if (!int.TryParse(stockStr, out int stock) || stock < 0)
                {
                    result.Errors.Add($"Row {rowIndex}: Invalid StockQuantity '{stockStr}'. Must be 0 or greater.");
                    result.FailedCount++;
                    continue;
                }

                try
                {
                    // 1. Resolve or Create Category
                    if (string.IsNullOrWhiteSpace(categoryName)) categoryName = "General";
                    var category = await _context.Categories
                        .FirstOrDefaultAsync(c => c.Name.ToLower() == categoryName.ToLower());
                    if (category == null)
                    {
                        category = new Category
                        {
                            Name = categoryName,
                            Description = $"Category for {categoryName}",
                            IsActive = true
                        };
                        _context.Categories.Add(category);
                        await _context.SaveChangesAsync();
                    }

                    // 2. Resolve or Create Publisher
                    if (string.IsNullOrWhiteSpace(publisherName)) publisherName = "General Publisher";
                    var publisher = await _context.Publishers
                        .FirstOrDefaultAsync(p => p.Name.ToLower() == publisherName.ToLower());
                    if (publisher == null)
                    {
                        publisher = new publisher
                        {
                            Name = publisherName,
                            Address = "N/A"
                        };
                        _context.Publishers.Add(publisher);
                        await _context.SaveChangesAsync();
                    }

                    // 3. Create Book
                    var newBook = new Book
                    {
                        Title = title,
                        ISBN = isbn,
                        Price = price,
                        StockQuantity = stock,
                        Description = string.IsNullOrWhiteSpace(description) ? title : description,
                        CategoryId = category.Id,
                        PublisherId = publisher.Id,
                        PublicationDate = DateTime.Now,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Books.Add(newBook);
                    await _context.SaveChangesAsync();

                    // 4. Resolve or Create Author (if provided)
                    if (!string.IsNullOrWhiteSpace(authorName))
                    {
                        var author = await _context.Authors
                            .FirstOrDefaultAsync(a => a.Name.ToLower() == authorName.ToLower());
                        if (author == null)
                        {
                            author = new Author
                            {
                                Name = authorName,
                                Biography = $"Author {authorName}",
                                DateOfBirth = DateTime.Now.AddYears(-30)
                            };
                            _context.Authors.Add(author);
                            await _context.SaveChangesAsync();
                        }

                        _context.BookAuthors.Add(new BookAuthor
                        {
                            BookId = newBook.Id,
                            AuthorId = author.Id
                        });
                        await _context.SaveChangesAsync();
                    }

                    result.SuccessCount++;
                    result.SuccessMessages.Add($"Book '{title}' imported successfully.");
                }
                catch (Exception ex)
                {
                    result.FailedCount++;
                    result.Errors.Add($"Row {rowIndex} ('{title}'): Error: {ex.Message}");
                }
            }

            return result;
        }
    }
}
