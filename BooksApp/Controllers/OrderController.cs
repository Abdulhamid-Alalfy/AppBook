using Domin.Models;
using infrastructure.Service;
using infrastructure.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BooksApp.Controllers
{
    [Authorize(Roles = "Admin,User")]
    public class OrderController : Controller
    {
        private readonly IOrder _orderService;
        private readonly ICart _cartService;
        private readonly UserManager<AppUser> _userManager;

        public OrderController(IOrder orderService, ICart cartService, UserManager<AppUser> userManager)
        {
            _orderService = orderService;
            _cartService = cartService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Checkout()
        {
            var userId = _userManager.GetUserId(User);
            var cart = await _cartService.GetCartAsync(userId!);

            if (cart.IsEmpty)
            {
                TempData["Error"] = "السلة فارغة";
                return RedirectToAction("Index", "Cart");
            }

            var user = await _userManager.GetUserAsync(User);
            var checkoutViewModel = new CheckOutVM
            {
                Cart = cart,
                ShippingAddress = user!.Address,
                ShippingCity = user.City,
                ShippingPostalCode = user.PostalCode,
                PhoneNumber = user.PhoneNumber ?? ""
            };

            return View(checkoutViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckOutVM model)
        {
            if (!Enum.IsDefined(model.PaymentMethod) || model.PaymentMethod != Domin.Models.PaymentMethod.CashOnDelivery)
            {
                ModelState.AddModelError(nameof(model.PaymentMethod), "Credit-card payments are unavailable until a payment provider is configured.");
            }

            if (!ModelState.IsValid)
            {
                var userId = _userManager.GetUserId(User);
                model.Cart = await _cartService.GetCartAsync(userId!);
                return View("Checkout", model);
            }

            try
            {
                var userId = _userManager.GetUserId(User);
                var orderId = await _orderService.CreateOrderAsync(userId!, model);

                TempData["Success"] = "تم تأكيد الطلب بنجاح";
                return RedirectToAction("Details", new { id = orderId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                var userId = _userManager.GetUserId(User);
                model.Cart = await _cartService.GetCartAsync(userId!);
                return View("Checkout", model);
            }
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            page = Math.Max(page, 1);
            var userId = _userManager.GetUserId(User);
            var ordersViewModel = await _orderService.GetUserOrdersAsync(userId!, page);

            return View(ordersViewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var userId = _userManager.GetUserId(User);
            var order = await _orderService.GetOrderByIdAsync(id, userId!);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = _userManager.GetUserId(User);
            var success = await _orderService.CancelOrderAsync(id, userId!);

            if (success)
            {
                TempData["Success"] = "تم إلغاء الطلب بنجاح";
            }
            else
            {
                TempData["Error"] = "لا يمكن إلغاء هذا الطلب";
            }

            return RedirectToAction("Details", new { id });
        }
    }
}
