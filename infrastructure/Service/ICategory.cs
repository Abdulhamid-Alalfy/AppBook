using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domin.Models;
using infrastructure.Data;
using infrastructure.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace infrastructure.Service
{
    public interface ICategory
    {
        Task<List<CategoryVM>> GetAllCategoriesAsync();
        Task<CategoryVM> GetCategoryByIdAsync(int id);
        Task<CategoryCreateVM> CreateCategoryAsync(CategoryCreateVM model);
        Task<CategoryVM> UpdateCategoryAsync(CategoryVM model);
        Task<bool> DeleteCategoryAsync(int id);
        Task<List<CategoryVM>> GetActiveCategoriesAsync();
    }

    public class CategoryServices : ICategory {

        private readonly DB _context;

        public CategoryServices(DB context )
        {
            _context = context;
          
        }

        public async Task<CategoryCreateVM> CreateCategoryAsync(CategoryCreateVM model)
        {
            var category = new Category
            {
                Name = model.Name,
                Description = model.Description,
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return new CategoryCreateVM
            {
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive
            };
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories
           .Include(c => c.Books)
           .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return false;

            // التحقق من وجود كتب مرتبطة بالفئة
            if (category.Books.Any())
            {
                // يمكن إما منع الحذف أو تعيين الفئة غير نشطة
                category.IsActive = false;
                _context.Categories.Update(category);
            }
            else
            {
                _context.Categories.Remove(category);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<CategoryVM>> GetActiveCategoriesAsync()
        {
            var categories = await _context.Categories
           .Include(c => c.Books)
           .Where(c => c.IsActive)
           .OrderBy(c => c.Name)
           .ToListAsync();

            return categories.Select(c => new CategoryVM
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                IsActive = c.IsActive,
                BookCount = c.Books.Count
            }).ToList();
        }

        public async Task<List<CategoryVM>> GetAllCategoriesAsync()
        {
            var categories = await _context.Categories.AsNoTracking()
            .Include(c => c.Books)
            .OrderBy(c => c.Name)
            .ToListAsync();

            return categories.Select(c => new CategoryVM
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                IsActive = c.IsActive,
                BookCount = c.Books.Count
            }).ToList();
        }

        public async Task<CategoryVM> GetCategoryByIdAsync(int id)
        {
            var category = await _context.Categories.AsNoTracking()
            .Include(c => c.Books)
            .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return null;

            return new CategoryVM
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,
                BookCount = category.Books.Count
            };
        }

        public async Task<CategoryVM> UpdateCategoryAsync(CategoryVM model)
        {
            var category = await _context.Categories
           .Include(c => c.Books)
           .FirstOrDefaultAsync(c => c.Id == model.Id);

            if (category == null)
                return null;

            category.Name = model.Name;
            category.Description = model.Description;
            category.IsActive = model.IsActive;

            _context.Categories.Update(category);
            await _context.SaveChangesAsync();

            return new CategoryVM
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,
                BookCount = category.Books.Count
            };
        }
    }

}
