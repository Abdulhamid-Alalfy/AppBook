using System;
using System.Collections.Generic;
using Domin.Models;

namespace infrastructure.ViewModel
{
    public class DashboardVM
    {
        // Summary Cards
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int TotalBooks { get; set; }
        public int TotalCustomers { get; set; }
        public int PendingOrders { get; set; }
        public int LowStockBooksCount { get; set; }

        // Top 5 Best Selling Books
        public List<TopBookStatVM> TopSellingBooks { get; set; } = new();

        // Order Status Distribution
        public Dictionary<string, int> OrderStatusCounts { get; set; } = new();

        // Monthly Revenue (Last 6 or 12 months)
        public List<MonthlyRevenueVM> MonthlyRevenue { get; set; } = new();

        // Weekly Revenue (Last 7 days)
        public List<DailyRevenueVM> WeeklyRevenue { get; set; } = new();

        // Recent Orders
        public List<RecentOrderVM> RecentOrders { get; set; } = new();

        // Low Stock Books Alert List
        public List<LowStockBookVM> LowStockBooks { get; set; } = new();
    }

    public class TopBookStatVM
    {
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Image { get; set; }
        public int UnitsSold { get; set; }
        public decimal TotalSales { get; set; }
    }

    public class MonthlyRevenueVM
    {
        public string MonthLabel { get; set; } = string.Empty; // e.g. "Jan 2026"
        public decimal Revenue { get; set; }
        public int OrdersCount { get; set; }
    }

    public class DailyRevenueVM
    {
        public string DayLabel { get; set; } = string.Empty; // e.g. "Mon", "Tue"
        public string DateString { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int OrdersCount { get; set; }
    }

    public class RecentOrderVM
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
    }

    public class LowStockBookVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public decimal Price { get; set; }
        public string? Image { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    public class BookImportResultVM
    {
        public int TotalRead { get; set; }
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public List<string> SuccessMessages { get; set; } = new();
        public List<string> Errors { get; set; } = new();
    }
}
