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
    public interface ICart
    {
        Task<CartVM> GetCartAsync(string userId);
        Task<bool> AddToCartAsync(string userId, int bookId, int quantity);
        Task<bool> UpdateCartItemAsync(string userId, int bookId, int quantity);
        Task<bool> RemoveFromCartAsync(string userId, int bookId);
        Task<bool> ClearCartAsync(string userId);
        Task<int> GetCartItemsCountAsync(string userId);
    }


    public class CartServices : ICart 
    {

        private readonly DB _context;

        public CartServices(DB context)
        {
            _context = context;
        }

        public async Task<CartVM> GetCartAsync(string userId)
        {
            var cart = await GetOrCreateCartAsync(userId);

            var cartItems = await _context.CartItems
                .Include(ci => ci.Book)
                .Where(ci => ci.CartId == cart.Id)
                .Select(ci => new CartItemViewModel
                {
                    Id = ci.Id,
                    BookId = ci.BookId,
                    BookName = ci.Book.Title,
                    BookPrice = ci.Book.Price,
                    Quantity = ci.Quantity,
                    BookImageUrl = ci.Book.Image,
                    AvailableStock = ci.Book.StockQuantity
                })
                .ToListAsync();

            return new CartVM
            {
                CartId = cart.Id,
                CartItems = cartItems
            };
        }

        public async Task<bool> AddToCartAsync(string userId, int bookId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(userId) || quantity <= 0)
                return false;

            try
            {
                var cart = await GetOrCreateCartAsync(userId);
                var book = await _context.Books.FindAsync(bookId);

                if (book == null || !book.IsActive || book.StockQuantity < quantity)
                    return false;

                var existingCartItem = await _context.CartItems
                    .FirstOrDefaultAsync(ci => ci.CartId == cart.Id && ci.BookId == bookId);

                if (existingCartItem != null)
                {
                    var newQuantity = existingCartItem.Quantity + quantity;
                    if (newQuantity > book.StockQuantity) return false;

                    existingCartItem.Quantity = newQuantity;
                }
                else
                {
                    var cartItem = new CartItem
                    {
                        CartId = cart.Id,
                        BookId = bookId,
                        Quantity = quantity,
                    };

                    _context.CartItems.Add(cartItem);
                }


                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateCartItemAsync(string userId, int bookId, int quantity)
        {
            try
            {
                var cart = await GetOrCreateCartAsync(userId);
                var cartItem = await _context.CartItems
                    .Include(ci => ci.Book)
                    .FirstOrDefaultAsync(ci => ci.CartId == cart.Id && ci.BookId == bookId);

                if (cartItem == null) return false;

                if (quantity <= 0)
                {
                    _context.CartItems.Remove(cartItem);
                }
                else
                {
                    if (quantity > cartItem.Book.StockQuantity) return false;
                    cartItem.Quantity = quantity;
                }


                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RemoveFromCartAsync(string userId, int bookId)
        {
            try
            {
                var cart = await GetOrCreateCartAsync(userId);
                var cartItem = await _context.CartItems
                    .FirstOrDefaultAsync(ci => ci.CartId == cart.Id && ci.BookId == bookId);

                if (cartItem == null) return false;

                _context.CartItems.Remove(cartItem);

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ClearCartAsync(string userId)
        {
            try
            {
                var cart = await GetOrCreateCartAsync(userId);
                var cartItems = await _context.CartItems
                    .Where(ci => ci.CartId == cart.Id)
                    .ToListAsync();

                _context.CartItems.RemoveRange(cartItems);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> GetCartItemsCountAsync(string userId)
        {
            var cart = await _context.Carts
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null) return 0;

            return await _context.CartItems
                .Where(ci => ci.CartId == cart.Id)
                .SumAsync(ci => ci.Quantity);
        }

        private async Task<Cart> GetOrCreateCartAsync(string userId)
        {
            var cart = await _context.Carts
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                };

                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }
    }
}
