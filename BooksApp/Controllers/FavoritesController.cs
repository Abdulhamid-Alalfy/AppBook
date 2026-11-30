using Domin.Models;
using infrastructure.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BooksApp.Controllers
{
    [Authorize(Roles = "Admin,User")]
    public class FavoritesController : Controller
    {
        private readonly IUser _favoritesService;
        private readonly UserManager<AppUser> _userManager;

        public FavoritesController(IUser favoritesService, UserManager<AppUser> userManager)
        {
            _favoritesService = favoritesService;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToFavorite(int bookId)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "AccountUser");
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            try
            {
                await _favoritesService.AddToFavoriteAsync(bookId, user);
                TempData["Success"] = "Book added to your favorites!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            var returnUrl = Request.Headers["Referer"].ToString();
            if (Uri.TryCreate(returnUrl, UriKind.Absolute, out var referrer) &&
                string.Equals(referrer.Host, Request.Host.Host, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(referrer.Scheme, Request.Scheme, StringComparison.OrdinalIgnoreCase))
            {
                return Redirect(referrer.PathAndQuery);
            }

            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Books");
        }

        public async Task<IActionResult> MyFavorites()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var favorites = await _favoritesService.GetFavoritesAsync(user);
            return View(favorites);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFromFavorite(int favoriteId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            try
            {
                await _favoritesService.RemoveFromFavoriteAsync(favoriteId, user.Id);
                TempData["Success"] = "Book removed from favorites.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("MyFavorites");
        }
    }
}
