using Domin.Models;
using infrastructure.Data;
using infrastructure.Service;
using infrastructure.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BooksApp.Controllers
{
    [Authorize]
    public class AccountUserController : Controller
    {
        private readonly IUser _accountService;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        public AccountUserController(IUser accountService, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _accountService = accountService;
            _signInManager = signInManager;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
                return RedirectToAction(nameof(Details), new { id = user.Id });
            return RedirectToAction(nameof(Login));
        }
        [AllowAnonymous]
        public IActionResult Login() => View();
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM model, string returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _accountService.LoginAsync(model);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                // نجلب المستخدم بعد تسجيل الدخول للتحقق من دوره
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null && await _userManager.IsInRoleAsync(user, "Admin"))
                    return RedirectToAction("Index", "Account", new { area = "Admin" });

                return RedirectToAction("Index", "Books");
            }

            ModelState.AddModelError(string.Empty, "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
            return View(model);
        }


        [AllowAnonymous]
        public IActionResult Register() => View();

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterUserVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _accountService.RegisterAsync(model);
            if (result.Succeeded)
                return RedirectToAction("Index", "Books");

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _accountService.LogoutAsync();
            return RedirectToAction("Login", "AccountUser");
        }

        public async Task<IActionResult> UpdateUser(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || !CanAccessUser(id))
                return NotFound();

            var model = await _accountService.GetUserForEditAsync(id);
            if (model == null)
                return NotFound();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUser(EditUserView model)
        {
            if (string.IsNullOrWhiteSpace(model.UserId) || !CanAccessUser(model.UserId))
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            var result = await _accountService.UpdateUserAsync(model);

            if (result.Succeeded)
            {
                TempData["Success"] = "تم تحديث البيانات بنجاح";
                return RedirectToAction(nameof(Details), new { id = model.UserId });
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }


        [HttpGet]
        public IActionResult ChgPass() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChgPass(ChgPass model)
        {
            var result = await _accountService.ChangePasswordAsync(model, User);
            if (result.Succeeded)
            {
                var user = await _userManager.GetUserAsync(User);
                TempData["Success"] = "تم تغيير كلمة المرور بنجاح";
                return RedirectToAction(nameof(Details), new { id = user?.Id });
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        public async Task<IActionResult> Details(string? id)
        {
            if (string.IsNullOrEmpty(id))
            {
                id = _userManager.GetUserId(User);
            }

            if (string.IsNullOrEmpty(id))
            {
                return RedirectToAction("Login");
            }

            if (!CanAccessUser(id))
                return NotFound();

            var userDetails = await _accountService.GetUserDetailsAsync(id);
            if (userDetails == null)
            {
                return RedirectToAction("Index", "Books");
            }

            return View(userDetails);
        }

        private bool CanAccessUser(string userId) =>
            User.IsInRole("Admin") || string.Equals(_userManager.GetUserId(User), userId, StringComparison.Ordinal);
    }
}
