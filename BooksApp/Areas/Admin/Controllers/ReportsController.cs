using System;
using System.IO;
using System.Threading.Tasks;
using infrastructure.Service;
using infrastructure.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BooksApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly IExcelService _excelService;

        public ReportsController(IExcelService excelService)
        {
            _excelService = excelService;
        }

        // GET: Admin/Reports
        public IActionResult Index()
        {
            return View();
        }

        // GET: Admin/Reports/ExportSales
        public async Task<IActionResult> ExportSales(DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var fileBytes = await _excelService.ExportSalesReportAsync(fromDate, toDate);
                var fileName = $"SalesReport_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to export sales report: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Admin/Reports/ExportInventory
        public async Task<IActionResult> ExportInventory()
        {
            try
            {
                var fileBytes = await _excelService.ExportInventoryReportAsync();
                var fileName = $"InventoryReport_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to export inventory report: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Admin/Reports/DownloadTemplate
        public async Task<IActionResult> DownloadTemplate()
        {
            try
            {
                var fileBytes = await _excelService.GenerateBookImportTemplateAsync();
                var fileName = "Books_Import_Template.xlsx";
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to download template: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/Reports/ImportBooks
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImportBooks(IFormFile? excelFile)
        {
            if (excelFile == null || excelFile.Length == 0)
            {
                TempData["Error"] = "Please select an Excel file (.xlsx) to upload.";
                return RedirectToAction(nameof(Index));
            }

            var extension = Path.GetExtension(excelFile.FileName).ToLower();
            if (extension != ".xlsx")
            {
                TempData["Error"] = "Invalid file type. Only Excel (.xlsx) files are supported.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var stream = excelFile.OpenReadStream();
                var result = await _excelService.ImportBooksFromExcelAsync(stream);

                if (result.SuccessCount > 0)
                {
                    TempData["Success"] = $"Successfully imported {result.SuccessCount} book(s)!";
                }

                if (result.FailedCount > 0)
                {
                    TempData["Error"] = $"Failed to import {result.FailedCount} book(s). See error details.";
                    TempData["ImportErrors"] = string.Join(Environment.NewLine, result.Errors);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred during import: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
