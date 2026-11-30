using Domin.Models;
using infrastructure.Service;
using infrastructure.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BooksApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AccountController : Controller
    {
        private readonly IAccount _accountService;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IuploadImage _iuploadImage;
        public AccountController(IuploadImage iuploadImage,IAccount accountService, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _accountService = accountService;
            _userManager = userManager;
            _signInManager = signInManager;
            _iuploadImage = iuploadImage;
        }
        public async Task<IActionResult> Index()
        {
            var users = await _accountService.GetAllUsersAsync();
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            var model = await _accountService.PrepareRegisterViewModelAsync();
            if (model.AvailableRoles != null && model.AvailableRoles.Contains("Admin"))
            {
                model.SelectedRoles = new List<string> { "Admin" };
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM model)
        {
            if (ModelState.IsValid)
            {
                if (model.SelectedRoles == null || !model.SelectedRoles.Any())
                {
                    model.SelectedRoles = new List<string> { "User" };
                }

                var result = await _accountService.RegisterUserAsync(model);
                if (result.Succeeded)
                {
                    TempData["Success"] = "تم إنشاء الحساب الإداري بنجاح! يمكنك الآن تسجيل الدخول.";
                    if (User.Identity != null && User.Identity.IsAuthenticated && User.IsInRole("Admin"))
                        return RedirectToAction("Index");

                    return RedirectToAction("Login");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            model.AvailableRoles = (await _accountService.PrepareRegisterViewModelAsync()).AvailableRoles;
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login() => View();

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM model, string returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _accountService.LoginUserAsync(model);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByNameAsync(model.Email);
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return View(model);
                }

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                if (await _userManager.IsInRoleAsync(user, "Admin"))
                    return RedirectToAction("Index", "Account", new { area = "Admin" });

                return RedirectToAction("Index", "Books");
            }

            ModelState.AddModelError(string.Empty, "Invalid Login.");
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _accountService.LogoutUserAsync();
            return RedirectToAction("Login", "AccountUser");
        }

        public async Task<IActionResult> Edit(string id)
        {
            var model = await _accountService.GetEditUserViewModelAsync(id);
            if (model == null) return RedirectToAction("NotFound", "Home");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditUserVM model)
        {
            // Image is optional on edit — keep existing if not uploaded
            ModelState.Remove(nameof(model.ImageFile));

            if (ModelState.IsValid)
            {
                var result = await _accountService.UpdateUserAsync(model);
                if (result.Succeeded)
                    return RedirectToAction("Index");

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            model.AvailableRoles = (await _accountService.PrepareRegisterViewModelAsync()).AvailableRoles;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var result = await _accountService.DeleteUserAsync(id);
            return RedirectToAction("Index");
        }

        public IActionResult ChgPass() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChgPass(ChgPass model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _accountService.ChangePasswordAsync(model, User);
            if (result.Succeeded)
            {
                return RedirectToAction("Index");
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest();

            var model = await _accountService.GetUserDetailsAsync(id);
            if (model == null)
                return NotFound();

            return View(model);
        }

        [AllowAnonymous]
        public IActionResult AccessDenied(string URL)
        {
            return View();
        }

    }
}
