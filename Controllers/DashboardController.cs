using System;
using System.Linq;
using System.Threading.Tasks;
using DukaanEase.Data;
using DukaanEase.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DukaanEase.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IProductRepository _productRepository;

        public DashboardController(AppDbContext context, IProductRepository productRepository)
        {
            _context = context;
            _productRepository = productRepository;
        }

        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                return await AdminDashboard();
            }
            else
            {
                return CashierDashboard();
            }
        }

        private async Task<IActionResult> AdminDashboard()
        {
            var today = DateTime.UtcNow.Date;
            var monthStart = new DateTime(today.Year, today.Month, 1);
            var prevMonthStart = monthStart.AddMonths(-1);
            var prevMonthEnd = monthStart.AddDays(-1);

            // KPI: Today's Sales
            ViewBag.TodaySales = await _context.Sales
                .Where(s => s.SaleDate >= today)
                .SumAsync(s => s.TotalAmount);

            // KPI: Monthly Revenue
            ViewBag.MonthlyRevenue = await _context.Sales
                .Where(s => s.SaleDate >= monthStart)
                .SumAsync(s => s.TotalAmount);

            // KPI: Estimated Profit = Sum( (SellingPrice - BuyingPrice) * Qty ) for all sales this month
            // For simplicity, we calculate profit over all time or current month. Let's do current month.
            var monthlySaleItems = await _context.SaleItems
                .Include(i => i.Sale)
                .Include(i => i.Product)
                .Where(i => i.Sale.SaleDate >= monthStart)
                .ToListAsync();

            decimal estimatedProfit = monthlySaleItems.Sum(i => (i.UnitPrice - i.Product.BuyingPrice) * i.Quantity);
            ViewBag.EstimatedProfit = estimatedProfit;

            // KPI: Total Asset Value = Sum(StockQuantity * BuyingPrice)
            var allProducts = await _context.Products.ToListAsync();
            ViewBag.TotalAssetValue = allProducts.Sum(p => p.StockQuantity * p.BuyingPrice);

            // Smart Low Stock Alert
            ViewBag.LowStockProducts = await _productRepository.GetLowStockProductsAsync();

            // Chart data: 7-day Sales Trend by default
            var sevenDaysAgo = today.AddDays(-6);
            var sevenDaySales = await _context.Sales
                .Where(s => s.SaleDate >= sevenDaysAgo)
                .GroupBy(s => s.SaleDate.Date)
                .Select(g => new { Date = g.Key, Total = g.Sum(s => s.TotalAmount) })
                .ToListAsync();
            
            // Format for Chart.js
            var dates = Enumerable.Range(0, 7).Select(offset => sevenDaysAgo.AddDays(offset).ToString("MMM dd")).ToList();
            var salesData = new List<decimal>();
            for (int i = 0; i < 7; i++)
            {
                var d = sevenDaysAgo.AddDays(i);
                var match = sevenDaySales.FirstOrDefault(s => s.Date == d);
                salesData.Add(match?.Total ?? 0);
            }
            ViewBag.ChartLabels = dates;
            ViewBag.ChartData = salesData;

            // Chart Data: Top 5 Products
            var topProducts = await _context.SaleItems
                .GroupBy(i => i.Product.Name)
                .Select(g => new { Name = g.Key, Qty = g.Sum(i => i.Quantity) })
                .OrderByDescending(x => x.Qty)
                .Take(5)
                .ToListAsync();
                
            ViewBag.TopProductLabels = topProducts.Select(t => t.Name).ToList();
            ViewBag.TopProductData = topProducts.Select(t => t.Qty).ToList();

            // Chart Data: Sales by Category (Donut)
            var categorySales = await _context.SaleItems
                .Include(i => i.Product).ThenInclude(p => p.Category)
                .GroupBy(i => i.Product.Category.Name)
                .Select(g => new { Category = g.Key ?? "Uncategorized", Total = g.Sum(i => i.Quantity * i.UnitPrice) })
                .OrderByDescending(x => x.Total)
                .Take(5)
                .ToListAsync();
            
            ViewBag.CategoryLabels = categorySales.Select(c => c.Category).ToList();
            ViewBag.CategoryData = categorySales.Select(c => c.Total).ToList();

            // Data Logs: Current Month Sales Log
            ViewBag.CurrentMonthSalesLog = await _context.SaleItems
                .Include(i => i.Sale)
                .Include(i => i.Product)
                .Where(i => i.Sale.SaleDate >= monthStart)
                .OrderByDescending(i => i.Sale.SaleDate)
                .Take(10)
                .ToListAsync();

            // Data Logs: Previous Month Sales Log
            ViewBag.PreviousMonthSalesLog = await _context.SaleItems
                .Include(i => i.Sale)
                .Include(i => i.Product)
                .Where(i => i.Sale.SaleDate >= prevMonthStart && i.Sale.SaleDate <= prevMonthEnd)
                .OrderByDescending(i => i.Sale.SaleDate)
                .Take(10)
                .ToListAsync();

            return View("Admin");
        }

        private IActionResult CashierDashboard()
        {
            return View("Cashier");
        }

        [HttpGet]
        public async Task<IActionResult> GetSalesTrend(int days = 7)
        {
            var today = DateTime.UtcNow.Date;
            var startDate = today.AddDays(-(days - 1));
            var trendSales = await _context.Sales
                .Where(s => s.SaleDate >= startDate)
                .GroupBy(s => s.SaleDate.Date)
                .Select(g => new { Date = g.Key, Total = g.Sum(s => s.TotalAmount) })
                .ToListAsync();
            
            var dates = Enumerable.Range(0, days).Select(offset => startDate.AddDays(offset).ToString("MMM dd")).ToList();
            var salesData = new List<decimal>();
            for (int i = 0; i < days; i++)
            {
                var d = startDate.AddDays(i);
                var match = trendSales.FirstOrDefault(s => s.Date == d);
                salesData.Add(match?.Total ?? 0);
            }
            return Json(new { labels = dates, data = salesData });
        }
    }
}
