using System.Security.Claims;
using Domin.Models;
using infrastructure.Service;
using infrastructure.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BooksApp.Controllers
{
    [Authorize(Roles = "Admin,User")]
    public class CartController : Controller
    {
        private readonly ICart _cartService;
        private readonly UserManager<AppUser> _userManager;

        public CartController(ICart cartService, UserManager<AppUser> userManager)
        {
            _cartService = cartService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "AccountUser");

            var cart = await _cartService.GetCartAsync(userId);
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int bookId, int quantity)
        {
            var isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                         Request.Headers["Accept"].ToString().Contains("application/json");

            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                if (isAjax)
                    return Json(new { success = false, message = "يجب تسجيل الدخول أولاً" });

                return RedirectToAction("Login", "AccountUser");
            }

            var result = await _cartService.UpdateCartItemAsync(userId, bookId, quantity);

            if (result)
            {
                if (isAjax)
                {
                    var cart = await _cartService.GetCartAsync(userId);
                    var item = cart.CartItems.FirstOrDefault(i => i.BookId == bookId);
                    return Json(new
                    {
                        success = true,
                        itemSubTotal = item?.SubTotal ?? 0,
                        totalAmount = cart.TotalAmount,
                        finalTotal = cart.FinalTotal,
                        totalItems = cart.TotalItems
                    });
                }

                return RedirectToAction(nameof(Index));
            }
            else
            {
                if (isAjax)
                    return Json(new { success = false, message = "فشل في تحديث الكمية" });

                TempData["Error"] = "فشل في تحديث الكمية";
                return RedirectToAction(nameof(Index));
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveItem(int bookId)
        {
            var isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                         Request.Headers["Accept"].ToString().Contains("application/json");

            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                if (isAjax)
                    return Json(new { success = false, message = "يجب تسجيل الدخول أولاً" });

                return RedirectToAction("Login", "AccountUser");
            }

            var result = await _cartService.RemoveFromCartAsync(userId, bookId);

            if (result)
            {
                if (isAjax)
                {
                    var cart = await _cartService.GetCartAsync(userId);
                    return Json(new
                    {
                        success = true,
                        totalAmount = cart.TotalAmount,
                        finalTotal = cart.FinalTotal,
                        totalItems = cart.TotalItems,
                        isEmpty = cart.IsEmpty
                    });
                }

                return RedirectToAction(nameof(Index));
            }
            else
            {
                if (isAjax)
                    return Json(new { success = false, message = "فشل في حذف المنتج" });

                TempData["Error"] = "فشل في حذف المنتج";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Cart/ClearCart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClearCart()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "AccountUser");

            var result = await _cartService.ClearCartAsync(userId);
            TempData[result ? "Success" : "Error"] = result
                ? "تم إفراغ عربة التسوق بنجاح"
                : "فشل في إفراغ عربة التسوق";

            return RedirectToAction("Index");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(AddToCartVM model)
        {
            var isAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                         Request.Headers["Accept"].ToString().Contains("application/json");

            if (!ModelState.IsValid)
            {
                if (isAjax)
                    return Json(new { success = false, message = "البيانات المدخلة غير صحيحة" });

                TempData["Error"] = "البيانات المدخلة غير صحيحة";
                return Redirect(Request.Headers["Referer"].FirstOrDefault() ?? "/Books/Index");
            }

            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                if (isAjax)
                    return Json(new { success = false, requireLogin = true, message = "يجب تسجيل الدخول أولاً لإضافة الكتاب إلى السلة" });

                return RedirectToAction("Login", "AccountUser");
            }

            var result = await _cartService.AddToCartAsync(userId, model.BookId, model.Quantity);

            if (result)
            {
                var itemsCount = await _cartService.GetCartItemsCountAsync(userId);
                if (isAjax)
                    return Json(new { success = true, itemsCount, message = "تم إضافة الكتاب إلى السلة بنجاح" });

                TempData["Success"] = "تم إضافة الكتاب إلى السلة بنجاح";
                return Redirect(Request.Headers["Referer"].FirstOrDefault() ?? "/Books/Index");
            }
            else
            {
                if (isAjax)
                    return Json(new { success = false, message = "فشل في إضافة الكتاب إلى السلة (الكمية غير متوفرة)" });

                TempData["Error"] = "فشل في إضافة الكتاب إلى السلة";
                return Redirect(Request.Headers["Referer"].FirstOrDefault() ?? "/Books/Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickAdd(int bookId, int quantity = 1)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return Json(new { success = false, message = "يجب تسجيل الدخول أولاً" });

            var result = await _cartService.AddToCartAsync(userId, bookId, quantity);
            if (result)
            {
                var itemsCount = await _cartService.GetCartItemsCountAsync(userId);
                return Json(new { success = true, itemsCount });
            }
            return Json(new { success = false, message = "فشل في إضافة المنتج" });
        }

        // GET: Cart/GetCount — used by navbar badge to load count on page load
        [HttpGet]
        public async Task<IActionResult> GetCount()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return Json(new { count = 0 });

            var count = await _cartService.GetCartItemsCountAsync(userId);
            return Json(new { count });
        }

        private string GetCurrentUserId() =>
     User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    }
}
