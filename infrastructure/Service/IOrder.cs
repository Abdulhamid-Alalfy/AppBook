using Domin.Models;
using infrastructure.Data;
using infrastructure.ViewModel;
using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace infrastructure.Service
{
    public interface IOrder
    {
        Task<int> CreateOrderAsync(string userId, CheckOutVM checkout);
        Task<OrderVM?> GetOrderByIdAsync(int orderId, string userId);
        Task<UserOrdersVM> GetUserOrdersAsync(string userId, int page = 1, int pageSize = 10);
        Task<UserOrdersVM> GetAllOrdersAsync(int page = 1, int pageSize = 10, Domin.Models.OrderStatus? status = null);
        Task<OrderVM?> GetOrderDetailsForAdminAsync(int orderId);
        Task<bool> UpdateOrderStatusAsync(int orderId, Domin.Models.OrderStatus status);
        Task<bool> CancelOrderAsync(int orderId, string userId);
    }

    public class OrderServices : IOrder
    {

        private readonly DB _context;
        private readonly ICart _cartService;
        private readonly INotificationService _notificationService;
        private readonly ILogger<OrderServices> _logger;

        public OrderServices(DB context, ICart cartService, INotificationService notificationService, ILogger<OrderServices> logger)
        {
            _context = context;
            _cartService = cartService;
            _notificationService = notificationService;
            _logger = logger;
        }

        public async Task<int> CreateOrderAsync(string userId, CheckOutVM checkout)
        {
            if (!Enum.IsDefined(checkout.PaymentMethod) || checkout.PaymentMethod != PaymentMethod.CashOnDelivery)
                throw new InvalidOperationException("Credit-card payments are unavailable until a payment provider is configured.");

            using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                // Get cart items
                var cart = await _context.Carts
                    .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Book)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null || !cart.CartItems.Any())
                    throw new InvalidOperationException("Ø§Ù„Ø³Ù„Ø© ÙØ§Ø±ØºØ©");

                // Validate stock availability
                foreach (var cartItem in cart.CartItems)
                {
                    if (!cartItem.Book.IsActive || cartItem.Quantity <= 0 || cartItem.Book.StockQuantity < cartItem.Quantity)
                        throw new InvalidOperationException($"Ø§Ù„ÙƒÙ…ÙŠØ© Ø§Ù„Ù…Ø·Ù„ÙˆØ¨Ø© Ù…Ù† ÙƒØªØ§Ø¨ '{cartItem.Book.Title}' ØºÙŠØ± Ù…ØªÙˆÙØ±Ø©");
                }

                // Calculate subtotal and shipping securely on server
                var subTotal = cart.CartItems.Sum(ci => ci.Quantity * ci.Book.Price);
                var shippingCost = subTotal >= 200m ? 0.00m : 25.00m;
                var totalAmount = subTotal + shippingCost;

                // Create order
                var order = new Order
                {
                    UserId = userId,
                    // A temporary unique value lets the database assign the order ID first.
                    OrderNumber = GenerateOrderNumber(),
                    TotalAmount = totalAmount,
                    Status = OrderStatus.Delivered,
                    PaymentMethod = checkout.PaymentMethod,
                    OrderDate = DateTime.Now,
                    ShippingAddress = checkout.ShippingAddress,
                    ShippingCity = checkout.ShippingCity,
                    ShippingPostalCode = checkout.ShippingPostalCode,
                    PhoneNumber = checkout.PhoneNumber,
                    Notes = checkout.Notes
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                order.OrderNumber = FormatOrderNumber(order.Id);
                await _context.SaveChangesAsync();

                // Create order items and update stock
                foreach (var cartItem in cart.CartItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        BookId = cartItem.BookId,
                        Quantity = cartItem.Quantity,
                        Price = cartItem.Book.Price
                    };

                    _context.OrderItems.Add(orderItem);

                    // Update book stock
                    cartItem.Book.StockQuantity -= cartItem.Quantity;
                }

                // Clear cart
                _context.CartItems.RemoveRange(cart.CartItems);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // إرسال إشعار تأكيد الطلب والتسليم للمستخدم
                try
                {
                    await _notificationService.CreateNotificationAsync(
                        userId: userId,
                        title: "تم إنشاء الطلب وتسليمه",
                        message: $"تم إنشاء طلبك رقم #{order.OrderNumber} بنجاح، وحالة الطلب الآن: تم التوصيل (Delivered).",
                        type: NotificationType.OrderDelivered,
                        targetUrl: $"/Order/Details/{order.Id}",
                        orderId: order.Id
                    );
                }
                catch (Exception notificationException)
                {
                    _logger.LogError(notificationException, "Order {OrderId} was created, but its confirmation notification failed.", order.Id);
                }

                return order.Id;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<OrderVM?> GetOrderByIdAsync(int orderId, string userId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .ThenInclude(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

            if (order == null) return null;

            return new OrderVM
            {
                Id = order.Id,
                OrderNumber = FormatOrderNumber(order.Id),
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                PaymentMethod = order.PaymentMethod,
                OrderDate = order.OrderDate,
                ShippingAddress = order.ShippingAddress,
                ShippingCity = order.ShippingCity,
                PhoneNumber = order.PhoneNumber,
                Notes = order.Notes,
                OrderItems = order.OrderItems.Select(oi => new OrderItemVM
                {
                    BookId = oi.BookId,
                    BookTitle = oi.Book.Title,
                    BookAuthor = string.Join(", ", oi.Book.BookAuthors.Select(ba => ba.Author != null ? ba.Author.Name : "")),
                    BookImageUrl = oi.Book.Image,
                    Quantity = oi.Quantity,
                    Price = oi.Price,
                    SubTotal = oi.Quantity * oi.Price
                }).ToList()
            };
        }

        public async Task<UserOrdersVM> GetUserOrdersAsync(string userId, int page = 1, int pageSize = 10)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);
            var query = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .ThenInclude(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate);

            var totalOrders = await query.CountAsync();

            var orders = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(o => new OrderVM
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    PaymentMethod = o.PaymentMethod,
                    OrderDate = o.OrderDate,
                    ShippingAddress = o.ShippingAddress,
                    ShippingCity = o.ShippingCity,
                    PhoneNumber = o.PhoneNumber,
                    Notes = o.Notes,
                    OrderItems = o.OrderItems.Select(oi => new OrderItemVM
                    {
                        BookId = oi.BookId,
                        BookTitle = oi.Book.Title,
                        BookAuthor = string.Join(", ", oi.Book.BookAuthors.Select(ba => ba.Author != null ? ba.Author.Name : "")),
                        BookImageUrl = oi.Book.Image,
                        Quantity = oi.Quantity,
                        Price = oi.Price,
                        SubTotal = oi.Quantity * oi.Price
                    }).ToList()
                })
                .ToListAsync();

            foreach (var order in orders)
                order.OrderNumber = FormatOrderNumber(order.Id);

            return new UserOrdersVM
            {
                Orders = orders,
                CurrentPage = page,
                PageSize = pageSize,
                TotalOrders = totalOrders
            };
        }

        public async Task<UserOrdersVM> GetAllOrdersAsync(int page = 1, int pageSize = 10, OrderStatus? status = null)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);
            var query = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(o => o.Status == status.Value);
            }

            query = query.OrderByDescending(o => o.OrderDate);

            var totalOrders = await query.CountAsync();

            var orders = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(o => new OrderVM
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    PaymentMethod = o.PaymentMethod,
                    OrderDate = o.OrderDate,
                    ShippingAddress = o.ShippingAddress,
                    ShippingCity = o.ShippingCity,
                    PhoneNumber = o.PhoneNumber,
                    Notes = o.Notes,
                    OrderItems = o.OrderItems.Select(oi => new OrderItemVM
                    {
                        BookId = oi.BookId,
                        BookTitle = oi.Book.Title,
                        BookImageUrl = oi.Book.Image,
                        Quantity = oi.Quantity,
                        Price = oi.Price,
                        SubTotal = oi.Quantity * oi.Price
                    }).ToList()
                })
                .ToListAsync();

            foreach (var order in orders)
                order.OrderNumber = FormatOrderNumber(order.Id);

            return new UserOrdersVM
            {
                Orders = orders,
                CurrentPage = page,
                PageSize = pageSize,
                TotalOrders = totalOrders
            };
        }

        public async Task<OrderVM?> GetOrderDetailsForAdminAsync(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .ThenInclude(b => b.BookAuthors)
                .ThenInclude(ba => ba.Author)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) return null;

            return new OrderVM
            {
                Id = order.Id,
                OrderNumber = FormatOrderNumber(order.Id),
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                PaymentMethod = order.PaymentMethod,
                OrderDate = order.OrderDate,
                ShippingAddress = order.ShippingAddress,
                ShippingCity = order.ShippingCity,
                PhoneNumber = order.PhoneNumber,
                Notes = order.Notes,
                OrderItems = order.OrderItems.Select(oi => new OrderItemVM
                {
                    BookId = oi.BookId,
                    BookTitle = oi.Book.Title,
                    BookAuthor = string.Join(", ", oi.Book.BookAuthors.Select(ba => ba.Author != null ? ba.Author.Name : "")),
                    BookImageUrl = oi.Book.Image,
                    Quantity = oi.Quantity,
                    Price = oi.Price,
                    SubTotal = oi.Quantity * oi.Price
                }).ToList()
            };
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Book)
                    .FirstOrDefaultAsync(o => o.Id == orderId);

                if (order == null) return false;

                var oldStatus = order.Status;
                if (!Enum.IsDefined(status)) return false;
                if (oldStatus == status) return true;

                order.Status = status;

                // Handle status transitions
                if (status == OrderStatus.Cancelled && oldStatus != OrderStatus.Cancelled)
                {
                    // Restore stock for books in cancelled order
                    foreach (var item in order.OrderItems)
                    {
                        if (item.Book != null)
                        {
                            item.Book.StockQuantity += item.Quantity;
                        }
                    }

                    // Create rejection notification for user
                    await _notificationService.CreateNotificationAsync(
                        userId: order.UserId,
                        title: $"تم إلغاء الطلب #{order.OrderNumber}",
                        message: $"تم إلغاء الطلب رقم #{order.OrderNumber}. يمكنك مراجعة تفاصيل الطلب أو التواصل مع الدعم الفني للمساعدة.",
                        type: NotificationType.OrderRejected,
                        targetUrl: $"/Order/Details/{order.Id}",
                        orderId: order.Id
                    );
                }
                else if (oldStatus == OrderStatus.Cancelled && status != OrderStatus.Cancelled)
                {
                    // Re-deduct stock if reactivating a cancelled order
                    foreach (var item in order.OrderItems)
                    {
                        if (item.Book != null)
                        {
                            item.Book.StockQuantity -= item.Quantity;
                        }
                    }
                }
                else if (status == OrderStatus.Processing && oldStatus != OrderStatus.Processing)
                {
                    await _notificationService.CreateNotificationAsync(
                        userId: order.UserId,
                        title: $"طلبك قيد التجهيز #{order.OrderNumber}",
                        message: $"يتم الآن تجهيز طلبك رقم #{order.OrderNumber} تمهيداً لشحنه.",
                        type: NotificationType.OrderProcessing,
                        targetUrl: $"/Order/Details/{order.Id}",
                        orderId: order.Id
                    );
                }
                else if (status == OrderStatus.Shipped && oldStatus != OrderStatus.Shipped)
                {
                    await _notificationService.CreateNotificationAsync(
                        userId: order.UserId,
                        title: $"تم شحن طلبك #{order.OrderNumber}",
                        message: $"طلبك رقم #{order.OrderNumber} في الطريق إليك الآن. يمكنك مراجعة تفاصيل الشحن.",
                        type: NotificationType.OrderShipped,
                        targetUrl: $"/Order/Details/{order.Id}",
                        orderId: order.Id
                    );
                }
                else if (status == OrderStatus.Delivered && oldStatus != OrderStatus.Delivered)
                {
                    await _notificationService.CreateNotificationAsync(
                        userId: order.UserId,
                        title: $"تم تسليم طلبك بنجاح #{order.OrderNumber}",
                        message: $"تم توصيل طلبك رقم #{order.OrderNumber} بنجاح. نتمنى لك قراءة ممتعة.",
                        type: NotificationType.OrderDelivered,
                        targetUrl: $"/Order/Details/{order.Id}",
                        orderId: order.Id
                    );
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<bool> CancelOrderAsync(int orderId, string userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Book)
                    .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

                if (order == null || (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Processing))
                    return false;

                // Restore book stock
                foreach (var orderItem in order.OrderItems)
                {
                    orderItem.Book.StockQuantity += orderItem.Quantity;
                }

                order.Status = OrderStatus.Cancelled;
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        private static string GenerateOrderNumber()
        {
            return $"ORD-{Guid.NewGuid():N}";
        }

        private static string FormatOrderNumber(int orderId) => orderId.ToString("D4");
    }
}

