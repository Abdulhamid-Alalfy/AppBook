using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using infrastructure.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace infrastructure.Service
{
    public interface IRole
    {
        Task<IEnumerable<RoleVM>> GetAllAsync();
        Task<RoleVM> GetByIdAsync(string id);
        Task<IdentityResult> CreateAsync(CreateRoleVM vm);
        Task<IdentityResult> UpdateAsync(RoleVM vm);
        Task<IdentityResult> DeleteAsync(string id);

    }

    public class Role : IRole
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public Role(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task<IdentityResult> CreateAsync(CreateRoleVM vm)
        {
         
            if (await _roleManager.RoleExistsAsync(vm.Name))
            {
                var error = new IdentityError { Description = $"Role '{vm.Name}' already exists." };
                return IdentityResult.Failed(error);
            }

      
            return await _roleManager.CreateAsync(new IdentityRole(vm.Name));
        }

        public async Task<IdentityResult> DeleteAsync(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                var error = new IdentityError { Description = $"Role with ID '{id}' not found." };
                return IdentityResult.Failed(error);
            }

            return await _roleManager.DeleteAsync(role);
        }

        public async Task<IEnumerable<RoleVM>> GetAllAsync()
        {
            return await _roleManager.Roles
                .AsNoTracking()
                .Select(r => new RoleVM
                {
                    Id = r.Id,
                    Name = r.Name
                })
                .ToListAsync();
        }

        public async Task<RoleVM> GetByIdAsync(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null) return null;

            return new RoleVM
            {
                Id = role.Id,
                Name = role.Name
            };
        }

        public async Task<IdentityResult> UpdateAsync(RoleVM vm)
        {
            var role = await _roleManager.FindByIdAsync(vm.Id);
            if (role == null)
            {
                var error = new IdentityError { Description = $"Role with ID '{vm.Id}' not found." };
                return IdentityResult.Failed(error);
            }

            if (role.Name != vm.Name && await _roleManager.RoleExistsAsync(vm.Name))
            {
                var dup = new IdentityError { Description = $"Role name '{vm.Name}' is already taken." };
                return IdentityResult.Failed(dup);
            }

            role.Name = vm.Name;
            return await _roleManager.UpdateAsync(role);
        }
    }

}
