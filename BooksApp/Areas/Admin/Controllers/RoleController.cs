using System.Threading.Tasks;
using infrastructure.Service;
using infrastructure.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BooksApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly IRole _roleService;

        public RoleController(IRole roleService)
        {
            _roleService = roleService;
        }

        public async Task<IActionResult> Index()
        {
            var roles = await _roleService.GetAllAsync();
            return View(roles);
        }

    
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateRoleVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);
            var result = await _roleService.CreateAsync(vm);
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Index));
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(vm);
        }
        public async Task<IActionResult> Edit(string id)
        {
            var vm = await _roleService.GetByIdAsync(id);
            if (vm == null) return NotFound();
            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RoleVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var result = await _roleService.UpdateAsync(vm);
            if (result.Succeeded)
                return RedirectToAction(nameof(Index));

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleService.GetByIdAsync(id);
            if (role != null && (role.Name.Equals("Admin", StringComparison.OrdinalIgnoreCase) || role.Name.Equals("User", StringComparison.OrdinalIgnoreCase)))
            {
                TempData["Error"] = "لا يمكن حذف الأدوار الأساسية للنظام (Admin / User).";
                return RedirectToAction(nameof(Index));
            }

            var result = await _roleService.DeleteAsync(id);
            if (!result.Succeeded)
            {
                TempData["Error"] = string.Join(", ", result.Errors.Select(e => e.Description));
            }
            else
            {
                TempData["Success"] = "تم حذف الدور بنجاح.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
