using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Domin.Models;
using infrastructure.ViewModel;
using Microsoft.AspNetCore.Identity;

namespace infrastructure.Service
{
    public interface IAccount
    {
        Task<List<ListUserVM>> GetAllUsersAsync();
        Task<RegisterVM> PrepareRegisterViewModelAsync();
        Task<IdentityResult> RegisterUserAsync(RegisterVM model);
        Task<SignInResult> LoginUserAsync(LoginVM model);
        Task<AppUser?> GetUserByEmailAsync(string email);
        Task LogoutUserAsync();
        Task<UserDetailsVM> GetUserDetailsAsync(string userId);
        Task<EditUserVM?> GetEditUserViewModelAsync(string id);
        Task<IdentityResult> UpdateUserAsync(EditUserVM model);
        Task<IdentityResult> DeleteUserAsync(string id);
        Task<IdentityResult> ChangePasswordAsync(ChgPass model, ClaimsPrincipal principal);
    }


    public class Account : IAccount
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IuploadImage imageService;
        public Account(IuploadImage _Im, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            imageService = _Im;
        }
        public async Task<IdentityResult> DeleteUserAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return IdentityResult.Failed(new IdentityError { Description = "User not found" });

            return await _userManager.DeleteAsync(user);
        }

        public async Task<List<ListUserVM>> GetAllUsersAsync()
        {
            var users = _userManager.Users.ToList();
            var result = new List<ListUserVM>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                result.Add(new ListUserVM
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    Image=user.Image,
                    Roles = roles.ToList()
                });
            }

            return result;
        }
        

        public async Task<EditUserVM?> GetEditUserViewModelAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return null;

            var roles = await _userManager.GetRolesAsync(user);

            return new EditUserVM
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                SelectedRoles = roles.ToList(),
                AvailableRoles = _roleManager.Roles.Select(r => r.Name).ToList(),
                ImagePath = user.Image,
                UserRoles = roles.ToList()
            };
        }

        public async Task<AppUser?> GetUserByEmailAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        public async Task<SignInResult> LoginUserAsync(LoginVM model)
        {
            return await _signInManager.PasswordSignInAsync(
            model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
        }

        public async Task LogoutUserAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public Task<RegisterVM> PrepareRegisterViewModelAsync()
        {
            var model = new RegisterVM
            {
                AvailableRoles = _roleManager.Roles.Select(r => r.Name).ToList()
            };
            return Task.FromResult(model);
        }

        public async Task<IdentityResult> RegisterUserAsync(RegisterVM model)
        {
            string imagePath = await imageService.UploadImageAsync(model.ImageFile);
            var user = new AppUser
            {
                FullName = model.FullName,
                Email = model.Email,
                UserName = model.Email,
                Image = imagePath
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded && model.SelectedRoles != null)
            {
                var rolesResult = await _userManager.AddToRolesAsync(user, model.SelectedRoles.Distinct());
                if (!rolesResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);
                    return rolesResult;
                }
            }

            return result;
        }

        public async Task<IdentityResult> UpdateUserAsync(EditUserVM model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
                return IdentityResult.Failed(new IdentityError { Description = "User not found" });

            var currentRoles = await _userManager.GetRolesAsync(user);
            var desiredRoles = (model.SelectedRoles ?? new List<string>())
                .Where(role => !string.IsNullOrWhiteSpace(role))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var role in desiredRoles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                    return IdentityResult.Failed(new IdentityError { Description = $"Role '{role}' does not exist." });
            }

            string? newImagePath = null;
            var oldImagePath = user.Image;
            if (model.ImageFile is { Length: > 0 })
            {
                newImagePath = await imageService.UploadImageAsync(model.ImageFile);
                if (!string.IsNullOrWhiteSpace(newImagePath))
                    user.Image = newImagePath;
            }
            user.FullName = model.FullName;
            user.Email = model.Email;
            user.UserName = model.Email;


            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                if (newImagePath != null)
                    imageService.DeleteImage(newImagePath);
                return result;
            }

            var rolesToRemove = currentRoles.Except(desiredRoles, StringComparer.OrdinalIgnoreCase).ToList();
            var rolesToAdd = desiredRoles.Except(currentRoles, StringComparer.OrdinalIgnoreCase).ToList();
            if (rolesToRemove.Count > 0)
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
                if (!removeResult.Succeeded)
                    return removeResult;
            }

            if (rolesToAdd.Count > 0)
            {
                var addResult = await _userManager.AddToRolesAsync(user, rolesToAdd);
                if (!addResult.Succeeded)
                {
                    // Restore removed roles if adding the requested roles fails.
                    if (rolesToRemove.Count > 0)
                        await _userManager.AddToRolesAsync(user, rolesToRemove);
                    return addResult;
                }
            }

            if (newImagePath != null && !string.IsNullOrWhiteSpace(oldImagePath))
                imageService.DeleteImage(oldImagePath);

            return result;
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
    }
}
