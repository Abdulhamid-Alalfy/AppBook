using infrastructure.Service;
using infrastructure.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BooksApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PublisherController : Controller
    {
        private readonly IPublisher _publisherService;

        public PublisherController(IPublisher publisherService)
        {
            _publisherService = publisherService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var publishers = await _publisherService.GetAllPublishersAsync();
                return View(publishers);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View(new List<PublisherVM>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var publisher = await _publisherService.GetPublisherByIdAsync(id);
                return View(publisher);
            }
            catch (KeyNotFoundException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PublisherCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var createdPublisher = await _publisherService.CreatePublisherAsync(model);
                TempData["SuccessMessage"] = "The publisher has been Create successfully\r\n";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var publisher = await _publisherService.GetPublisherByIdAsync(id);
                return View(publisher);
            }
            catch (KeyNotFoundException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PublisherVM model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            // Remove ImagePath validation — it's optional on edit (keep existing if not uploaded)
            ModelState.Remove(nameof(model.ImagePath));

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var updatedPublisher = await _publisherService.UpdatePublisherAsync(model);
                TempData["SuccessMessage"] = "The publisher has been updated successfully\r\n";
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }


        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var publisher = await _publisherService.GetPublisherByIdAsync(id);
                return View(publisher);
            }
            catch (KeyNotFoundException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Publisher/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _publisherService.DeletePublisherAsync(id);
                TempData["SuccessMessage"] = "The publisher has been successfully deleted\r\n";
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // API Methods for AJAX calls
        [HttpGet]
        public async Task<IActionResult> GetPublishers()
        {
            try
            {
                var publishers = await _publisherService.GetAllPublishersAsync();
                return Json(new { success = true, data = publishers });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPublisher(int id)
        {
            try
            {
                var publisher = await _publisherService.GetPublisherByIdAsync(id);
                return Json(new { success = true, data = publisher });
            }
            catch (KeyNotFoundException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
