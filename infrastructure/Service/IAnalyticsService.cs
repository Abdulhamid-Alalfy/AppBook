using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domin.Models;
using infrastructure.Data;
using infrastructure.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace infrastructure.Service
{
    public interface IAnalyticsService
    {
        Task<DashboardVM> GetDashboardDataAsync();
    }

    public class AnalyticsService : IAnalyticsService
    {
        private readonly DB _context;
        private readonly UserManager<AppUser> _userManager;

        public AnalyticsService(DB context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<DashboardVM> GetDashboardDataAsync()
        {
            var model = new DashboardVM();

            // 1. Basic Counts & Totals
            var validOrdersQuery = _context.Orders.Where(o => o.Status != OrderStatus.Cancelled);
            model.TotalRevenue = await validOrdersQuery.SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
            model.TotalOrders = await _context.Orders.CountAsync();
            model.PendingOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Pending);
            model.TotalBooks = await _context.Books.CountAsync(b => b.IsActive);
            var customers = await _userManager.GetUsersInRoleAsync("User");
            model.TotalCustomers = customers.Count;
            model.LowStockBooksCount = await _context.Books.CountAsync(b => b.IsActive && b.StockQuantity <= 5);

            // 2. Top 5 Best Selling Books
            var topBookItems = await _context.OrderItems
                .Where(oi => oi.Order.Status != OrderStatus.Cancelled)
                .GroupBy(oi => new { oi.BookId, oi.Book.Title, oi.Book.Image })
                .Select(g => new TopBookStatVM
                {
                    BookId = g.Key.BookId,
                    Title = g.Key.Title,
                    Image = g.Key.Image,
                    UnitsSold = g.Sum(x => x.Quantity),
                    TotalSales = g.Sum(x => x.Quantity * x.Price)
                })
                .OrderByDescending(x => x.UnitsSold)
                .Take(5)
                .ToListAsync();

            model.TopSellingBooks = topBookItems;

            // 3. Order Status Distribution
            var statusCounts = await _context.Orders
                .GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
                .ToListAsync();

            // Ensure all enum statuses are represented
            foreach (OrderStatus status in Enum.GetValues(typeof(OrderStatus)))
            {
                var found = statusCounts.FirstOrDefault(sc => sc.Status == status.ToString());
                model.OrderStatusCounts[status.ToString()] = found?.Count ?? 0;
            }

            // 4. Monthly Revenue (Past 6 Months)
            var now = DateTime.Now;
            for (int i = 5; i >= 0; i--)
            {
                var targetMonth = now.AddMonths(-i);
                var year = targetMonth.Year;
                var month = targetMonth.Month;

                var monthlyOrders = await _context.Orders
                    .Where(o => o.OrderDate.Year == year && o.OrderDate.Month == month && o.Status != OrderStatus.Cancelled)
                    .ToListAsync();

                model.MonthlyRevenue.Add(new MonthlyRevenueVM
                {
                    MonthLabel = targetMonth.ToString("MMM yyyy"),
                    Revenue = monthlyOrders.Sum(o => o.TotalAmount),
                    OrdersCount = monthlyOrders.Count
                });
            }

            // 5. Weekly Revenue (Past 7 Days)
            for (int i = 6; i >= 0; i--)
            {
                var targetDate = DateTime.Today.AddDays(-i);
                var nextDate = targetDate.AddDays(1);

                var dailyOrders = await _context.Orders
                    .Where(o => o.OrderDate >= targetDate && o.OrderDate < nextDate && o.Status != OrderStatus.Cancelled)
                    .ToListAsync();

                model.WeeklyRevenue.Add(new DailyRevenueVM
                {
                    DayLabel = targetDate.ToString("ddd"),
                    DateString = targetDate.ToString("dd MMM"),
                    Revenue = dailyOrders.Sum(o => o.TotalAmount),
                    OrdersCount = dailyOrders.Count
                });
            }

            // 6. Recent Orders (Top 6)
            model.RecentOrders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .Take(6)
                .Select(o => new RecentOrderVM
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = o.User != null ? (o.User.FullName ?? o.User.UserName ?? "Customer") : "Customer",
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status
                })
                .ToListAsync();

            // 7. Low Stock Books (Top 6)
            model.LowStockBooks = await _context.Books
                .Include(b => b.Category)
                .Where(b => b.IsActive && b.StockQuantity <= 5)
                .OrderBy(b => b.StockQuantity)
                .Take(6)
                .Select(b => new LowStockBookVM
                {
                    Id = b.Id,
                    Title = b.Title,
                    StockQuantity = b.StockQuantity,
                    Price = b.Price,
                    Image = b.Image,
                    CategoryName = b.Category != null ? b.Category.Name : "N/A"
                })
                .ToListAsync();

            return model;
        }
    }
}
