using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Domin.Models;
using infrastructure.Data;
using infrastructure.ViewModel;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace infrastructure.Service
{
    public  interface IUser
    {
        Task<SignInResult> LoginAsync(LoginVM model);
        Task<IdentityResult> RegisterAsync(RegisterUserVM model);
        Task LogoutAsync();
        Task<UserDetailsVM> GetUserDetailsAsync(string userId);
        Task<IdentityResult> ChangePasswordAsync(ChgPass model, ClaimsPrincipal principal);
        Task<EditUserView> GetUserForEditAsync(string userId);
        Task<IdentityResult> UpdateUserAsync(EditUserView model);
        Task AddToFavoriteAsync(int BookId, AppUser user);
        Task<List<UserFavorite>> GetFavoritesAsync(AppUser user);
        Task RemoveFromFavoriteAsync(int favoriteId, string? userId = null);
    }

    public class UserService : IUser 
    {

        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly DB _context;
        private readonly IuploadImage _imageFileService;
        private readonly IWebHostEnvironment _env;

        public UserService(IuploadImage imageFileServices, IWebHostEnvironment env, DB context, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _imageFileService = imageFileServices;
            _env = env;
        }
        public async Task<SignInResult> LoginAsync(LoginVM model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return SignInResult.Failed;

            return await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, true);
        }

        public async Task<IdentityResult> RegisterAsync(RegisterUserVM model)
        {

            string imagePath = await _imageFileService.UploadImageAsync(model.ImageFile);
            var user = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                Image = imagePath
            };
           
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return result;

            await _userManager.AddToRoleAsync(user, "User");
            await _signInManager.SignInAsync(user, isPersistent: true);
            return result;
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<UserDetailsVM> GetUserDetailsAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return null;
            var roles = await _userManager.GetRolesAsync(user);
            var userDetails = new UserDetailsVM
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Image = user.Image,
                Roles = roles.ToList()

            };

            return userDetails;
        }

        public async Task<IdentityResult> ChangePasswordAsync(ChgPass model, ClaimsPrincipal principal)
        {
            var user = await _userManager.GetUserAsync(principal);
            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError { Description = "User not found." });
            }

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
            }
            return result;
        }

        public async Task<EditUserView> GetUserForEditAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return null;

            return new EditUserView
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhotoPath = user.Image
            };
        }

        public async Task<IdentityResult> UpdateUserAsync(EditUserView model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
                return IdentityResult.Failed(new IdentityError { Description = "User not found." });


            if (model.ImageFile != null)
            {
                if (!string.IsNullOrEmpty(user.Image))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, user.Image.TrimStart('/'));
                    if (File.Exists(oldPath))
                        File.Delete(oldPath);
                }


                var newPath = await _imageFileService.UploadImageAsync(model.ImageFile);
                user.Image = newPath;
            }


            user.FullName = model.FullName;
            user.Email = model.Email;

            return await _userManager.UpdateAsync(user);
        }

        public async Task AddToFavoriteAsync(int BookId, AppUser user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            var book = await _context.Books.FindAsync(BookId);
            if (book == null)
                throw new Exception("الكتاب غير موجود");

            var existingFavorite = await _context.UserFavorites
                .FirstOrDefaultAsync(f => f.BookId == BookId && f.UserId == user.Id);

            if (existingFavorite == null)
            {
                var favorite = new UserFavorite
                {
                    BookId = BookId,
                    UserId = user.Id
                };

                _context.UserFavorites.Add(favorite);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<UserFavorite>> GetFavoritesAsync(AppUser user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            var favorites = await _context.UserFavorites
                .Where(f => f.UserId == user.Id && f.Book != null)
                .Include(f => f.Book)
                    .ThenInclude(b => b.Category)
                .Include(f => f.Book)
                    .ThenInclude(b => b.BookAuthors)
                        .ThenInclude(ba => ba.Author)
                .ToListAsync();

            return favorites;
        }

        public async Task RemoveFromFavoriteAsync(int favoriteId, string? userId = null)
        {
            var favorite = await _context.UserFavorites.FindAsync(favoriteId);
            if (favorite == null)
                throw new Exception("Favorite not found");

            if (!string.IsNullOrEmpty(userId) && favorite.UserId != userId)
                throw new UnauthorizedAccessException("You are not authorized to remove this item.");

            _context.UserFavorites.Remove(favorite);
            await _context.SaveChangesAsync();
        }
    }
}
