using Domin.Models;
using infrastructure.Service;
using infrastructure.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BooksApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrderController : Controller
    {
        private readonly IOrder _orderService;

        public OrderController(IOrder orderService)
        {
            _orderService = orderService;
        }

        // GET: Admin/Order
        public async Task<IActionResult> Index(int page = 1, OrderStatus? status = null)
        {
            page = Math.Max(page, 1);
            ViewBag.SelectedStatus = status;
            var orders = await _orderService.GetAllOrdersAsync(page, 10, status);
            return View(orders);
        }

        // GET: Admin/Order/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetOrderDetailsForAdminAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }

        // POST: Admin/Order/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int orderId, OrderStatus status)
        {
            var result = await _orderService.UpdateOrderStatusAsync(orderId, status);
            if (result)
            {
                TempData["Success"] = "تم تحديث حالة الطلب بنجاح";
            }
            else
            {
                TempData["Error"] = "فشل في تحديث حالة الطلب";
            }
            return RedirectToAction(nameof(Details), new { id = orderId });
        }
    }
}
