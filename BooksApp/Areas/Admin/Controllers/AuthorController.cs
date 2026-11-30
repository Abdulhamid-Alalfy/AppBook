using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using infrastructure.Service;
using infrastructure.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BooksApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AuthorController : Controller
    {
        private readonly IAuthor _authorService;

        public AuthorController(IAuthor authorService)
        {
            _authorService = authorService;
        }

        // GET: Admin/Author
        public async Task<IActionResult> Index()
        {
            try
            {
                var authors = await _authorService.GetAllAuthorsAsync();
                return View(authors);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while loading data.";
                return View(new List<AuthorVM>());
            }
        }

        // GET: Admin/Author/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            try
            {
                var author = await _authorService.GetAuthorByIdAsync(id);
                if (author == null)
                {
                    return NotFound();
                }

                return View(author);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while loading data.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Admin/Author/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Author/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AuthorCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var result = await _authorService.CreateAuthorAsync(model);
                if (result != null)
                {
                    TempData["SuccessMessage"] = "The author has been created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to create the author.";
                    return View(model);
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Failed to create the author.";
                return View(model);
            }
        }

        // GET: Admin/Author/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            try
            {
                var author = await _authorService.GetAuthorByIdAsync(id);
                if (author == null)
                {
                    return NotFound();
                }

                return View(author);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while loading data.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/Author/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AuthorVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var result = await _authorService.UpdateAuthorAsync(model);
                if (result != null)
                {
                    TempData["SuccessMessage"] = "The author has been updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to update the author.";
                    return View(model);
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while updating the author.";
                return View(model);
            }
        }

        // GET: Admin/Author/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            try
            {
                var author = await _authorService.GetAuthorByIdAsync(id);
                if (author == null)
                {
                    return NotFound();
                }

                return View(author);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while loading data.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/Author/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var result = await _authorService.DeleteAuthorAsync(id);
                if (result)
                {
                    TempData["SuccessMessage"] = "The author was deleted successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to delete the author.";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the author.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Author/GetAuthorsByBook/5
        public async Task<IActionResult> GetAuthorsByBook(int bookId)
        {
            if (bookId <= 0)
            {
                return BadRequest();
            }

            try
            {
                var authors = await _authorService.GetAuthorsByBookIdAsync(bookId);
                return Json(authors);
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while loading data.");
            }
        }

        // GET: Admin/Author/CheckAuthorExists/5
        public async Task<IActionResult> CheckAuthorExists(int id)
        {
            try
            {
                var exists = await _authorService.AuthorExistsAsync(id);
                return Json(new { exists = exists });
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while checking the author existence.");
            }
        }
    }
}
