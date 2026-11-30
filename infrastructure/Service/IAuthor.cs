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
    public interface IAuthor
    {
        Task<List<AuthorVM>> GetAllAuthorsAsync();
        Task<AuthorVM> GetAuthorByIdAsync(int id);
        Task<AuthorCreateVM> CreateAuthorAsync(AuthorCreateVM model);
        Task<AuthorVM> UpdateAuthorAsync(AuthorVM model);
        Task<bool> DeleteAuthorAsync(int id);
        Task<List<AuthorVM>> GetAuthorsByBookIdAsync(int bookId);
        Task<bool> AuthorExistsAsync(int id);
    }

    public class AuthorServices : IAuthor
    {
        private readonly DB _context;
        public AuthorServices(DB context)
        {
            _context = context;
        }

        public async Task<bool> AuthorExistsAsync(int id)
        {
            return await _context.Authors.AnyAsync(a => a.Id == id);
        }

        public async Task<AuthorCreateVM> CreateAuthorAsync(AuthorCreateVM model)
        {
            try
            {
                var author = new Author
                {
                    Name = model.Name,
                    Biography = model.Biography,
                    DateOfBirth = model.DateOfBirth,
                    DateOfDeath = model.DateOfDeath,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Authors.Add(author);
                await _context.SaveChangesAsync();

               
                return new AuthorCreateVM
                {
                    Name = author.Name,
                    Biography = author.Biography,
                    DateOfBirth = author.DateOfBirth,
                    DateOfDeath = author.DateOfDeath,
                    BookCount = 0
                };
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<bool> DeleteAuthorAsync(int id)
        {
            try
            {
                var author = await _context.Authors.FindAsync(id);
                if (author == null)
                    return false;
                _context.Authors.Remove(author);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<List<AuthorVM>> GetAllAuthorsAsync()
        {
            try
            {
                var authors = await _context.Authors.AsNoTracking()
                    .Include(a => a.BookAuthors)
                    .Select(a => new AuthorVM
                    {
                        Id = a.Id,
                        Name = a.Name,
                        Biography = a.Biography,
                        DateOfBirth = a.DateOfBirth,
                        DateOfDeath = a.DateOfDeath,
                        BookCount = a.BookAuthors.Count()
                    })
                    .ToListAsync();

                return authors;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<AuthorVM> GetAuthorByIdAsync(int id)
        {
            try
            {
                var author = await _context.Authors.AsNoTracking()
                    .Include(a => a.BookAuthors)
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (author == null)
                    return null;

                return new AuthorVM
                {
                    Id = author.Id,
                    Name = author.Name,
                    Biography = author.Biography,
                    DateOfBirth = author.DateOfBirth,
                    DateOfDeath = author.DateOfDeath,
                    BookCount = author.BookAuthors.Count()
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<AuthorVM>> GetAuthorsByBookIdAsync(int bookId)
        {
            try
            {
                var authors = await _context.Authors.AsNoTracking()
                    .Include(a => a.BookAuthors)
                    .Where(a => a.BookAuthors.Any(ba => ba.BookId == bookId))
                    .Select(a => new AuthorVM
                    {
                        Id = a.Id,
                        Name = a.Name,
                        Biography = a.Biography,
                        DateOfBirth = a.DateOfBirth,
                        DateOfDeath = a.DateOfDeath,
                        BookCount = a.BookAuthors.Count()
                    })
                    .ToListAsync();

                return authors;
            }
            catch (Exception)
            {
                return new List<AuthorVM>();
            }
        }

        public async Task<AuthorVM> UpdateAuthorAsync(AuthorVM model)
        {
            try
            {
                var existingAuthor = await _context.Authors.Include(a => a.BookAuthors).FirstOrDefaultAsync(a => a.Id == model.Id);
                if (existingAuthor == null)
                    return null;

                existingAuthor.Name = model.Name;
                existingAuthor.Biography = model.Biography;
                existingAuthor.DateOfBirth = model.DateOfBirth;
                existingAuthor.DateOfDeath = model.DateOfDeath;

                _context.Authors.Update(existingAuthor);
                await _context.SaveChangesAsync();
                return new AuthorVM
                {
                    Id = existingAuthor.Id,
                    Name = existingAuthor.Name,
                    Biography = existingAuthor.Biography,
                    DateOfBirth = existingAuthor.DateOfBirth,
                    DateOfDeath = existingAuthor.DateOfDeath,
                    BookCount = existingAuthor.BookAuthors.Count()
                };
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
