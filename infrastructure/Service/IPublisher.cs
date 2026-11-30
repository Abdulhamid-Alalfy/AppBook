using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domin.Models;
using infrastructure.Data;
using infrastructure.ViewModel;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

namespace infrastructure.Service
{
    public interface IPublisher
    {
        Task<List<PublisherVM>> GetAllPublishersAsync();
        Task<PublisherVM> GetPublisherByIdAsync(int id);
        Task<PublisherCreateVM> CreatePublisherAsync(PublisherCreateVM model);
        Task<PublisherVM> UpdatePublisherAsync(PublisherVM model);
        Task<bool> DeletePublisherAsync(int id);
    }

    public class PublisherServices : IPublisher
    {
        private readonly DB _context;
        private readonly IuploadImage imageService;
        private readonly IWebHostEnvironment _env;
        public PublisherServices(DB context,IuploadImage Image,IWebHostEnvironment env)
        {
            _context = context;
            imageService = Image;
            _env = env;
        }
        public async Task<PublisherCreateVM> CreatePublisherAsync(PublisherCreateVM model)
        {
            try
            {
                // Check if publisher with same name already exists
                var existingPublisher = await _context.Publishers
                    .FirstOrDefaultAsync(p => p.Name.ToLower() == model.Name.ToLower());

                if (existingPublisher != null)
                {
                    throw new InvalidOperationException("\r\nThere is already a publisher with the same name.");
                }

                string ImageFile = await imageService.UploadImageAsync(model.ImagePath);
                var publisher = new publisher
                {
                    Name = model.Name,
                    Address = model.Address,
                    Phone = model.Phone,
                    Email = model.Email,
                    Image=ImageFile,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Publishers.Add(publisher);
                await _context.SaveChangesAsync();

                return new PublisherCreateVM
                {
                    Name = publisher.Name,
                    Address = publisher.Address,
                    Phone = publisher.Phone,
                    Email = publisher.Email,
                    Image = ImageFile,
                    BookCount = 0
                };
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the publisher.\r\n", ex);
            }
        }

        public async Task<bool> DeletePublisherAsync(int id)
        {
            try
            {
                var publisher = await _context.Publishers
                    .Include(p => p.Books)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (publisher == null)
                {
                    throw new KeyNotFoundException($"Not Found {id}");
                }

                // Check if publisher has books
                if (publisher.Books.Any())
                {
                    throw new InvalidOperationException("The publisher cannot be removed because it contains books.\r\n");
                }

                _context.Publishers.Remove(publisher);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while Delete publisher data", ex);
            }
        }
        

        public async Task<List<PublisherVM>> GetAllPublishersAsync()
        {
            try
            {
                var publishers = await _context.Publishers.AsNoTracking()
                    .Include(p => p.Books)
                    .Select(p => new PublisherVM
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Address = p.Address,
                        Phone = p.Phone,
                        Email = p.Email,
                        Image=p.Image,
                        BookCount = p.Books.Count()
                    })
                    .ToListAsync();

                return publishers;
            }
            catch (Exception ex)
            {
                // Log the exception
                throw new Exception("An error occurred while fetching publisher data", ex);
            }
        }

        public async Task<PublisherVM> GetPublisherByIdAsync(int id)
        {
            try
            {
                var publisher = await _context.Publishers
                    .Include(p => p.Books)
                    .Where(p => p.Id == id)
                    .Select(p => new PublisherVM
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Address = p.Address,
                        Phone = p.Phone,
                        Email = p.Email,
                        Image = p.Image,
                        BookCount = p.Books.Count()
                    })
                    .FirstOrDefaultAsync();

                if (publisher == null)
                {
                    throw new KeyNotFoundException($"\r\nPublisher not found by number {id}");
                }

                return publisher;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("\r\nAn error occurred while fetching publisher data.", ex);
            }
        }

        public async Task<PublisherVM> UpdatePublisherAsync(PublisherVM model)
        {
            try
            {
                var publisher = await _context.Publishers
                    .Include(p => p.Books)
                    .FirstOrDefaultAsync(p => p.Id == model.Id);
                if (publisher == null)
                    throw new KeyNotFoundException($"Publisher with ID {model.Id} not found.");
                var nameConflict = await _context.Publishers
                    .AnyAsync(p => p.Name.ToLower() == model.Name.ToLower() && p.Id != model.Id);
                if (nameConflict)
                    throw new InvalidOperationException("Another publisher with this name already exists.");
                publisher.Name = model.Name;
                publisher.Address = model.Address;
                publisher.Phone = model.Phone;
                publisher.Email = model.Email;
                if (model.ImagePath != null)
                {
                    if (!string.IsNullOrEmpty(publisher.Image))
                    {
                        var oldPath = Path.Combine(_env.WebRootPath, publisher.Image.TrimStart('/'));
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }

                    publisher.Image = await imageService.UploadImageAsync(model.ImagePath);
                }
                await _context.SaveChangesAsync();
                return new PublisherVM
                {
                    Id = publisher.Id,
                    Name = publisher.Name,
                    Address = publisher.Address,
                    Phone = publisher.Phone,
                    Email = publisher.Email,
                    Image = publisher.Image,
                    BookCount = publisher.Books.Count
                };
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while updating the publisher", ex);
            }
        }

    }
}

