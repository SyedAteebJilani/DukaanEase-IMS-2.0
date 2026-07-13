using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DukaanEase.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace DukaanEase.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> SalesReport(DateTime? startDate, DateTime? endDate, bool export = false)
        {
            var query = _context.Sales.Include(s => s.Customer).Include(s => s.Cashier).AsQueryable();
            
            if (startDate.HasValue) query = query.Where(s => s.SaleDate >= startDate.Value);
            if (endDate.HasValue) query = query.Where(s => s.SaleDate <= endDate.Value.AddDays(1).AddTicks(-1));

            var sales = await query.OrderByDescending(s => s.SaleDate).ToListAsync();

            if (export)
            {
                return GenerateExcel("Sales_Report", ws => {
                    ws.Cells[1, 1].Value = "Sale ID";
                    ws.Cells[1, 2].Value = "Date";
                    ws.Cells[1, 3].Value = "Customer";
                    ws.Cells[1, 4].Value = "Amount";

                    for (int i = 0; i < sales.Count; i++)
                    {
                        ws.Cells[i + 2, 1].Value = sales[i].Id;
                        ws.Cells[i + 2, 2].Value = sales[i].SaleDate.ToString("yyyy-MM-dd HH:mm");
                        ws.Cells[i + 2, 3].Value = sales[i].Customer?.Name ?? "Walk-in";
                        ws.Cells[i + 2, 4].Value = sales[i].TotalAmount;
                    }
                });
            }

            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
            return View(sales);
        }

        [HttpGet]
        public async Task<IActionResult> InventoryValuation(bool export = false)
        {
            var products = await _context.Products.Include(p => p.Category).ToListAsync();
            
            if (export)
            {
                return GenerateExcel("Inventory_Valuation", ws => {
                    ws.Cells[1, 1].Value = "Product ID";
                    ws.Cells[1, 2].Value = "Name";
                    ws.Cells[1, 3].Value = "Category";
                    ws.Cells[1, 4].Value = "Stock";
                    ws.Cells[1, 5].Value = "Unit Cost";
                    ws.Cells[1, 6].Value = "Total Value";

                    for (int i = 0; i < products.Count; i++)
                    {
                        ws.Cells[i + 2, 1].Value = products[i].Id;
                        ws.Cells[i + 2, 2].Value = products[i].Name;
                        ws.Cells[i + 2, 3].Value = products[i].Category?.Name;
                        ws.Cells[i + 2, 4].Value = products[i].StockQuantity;
                        ws.Cells[i + 2, 5].Value = products[i].BuyingPrice;
                        ws.Cells[i + 2, 6].Value = products[i].StockQuantity * products[i].BuyingPrice;
                    }
                });
            }

            return View(products);
        }

        private FileResult GenerateExcel(string fileName, Action<ExcelWorksheet> populateSheet)
        {
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Report");
                populateSheet(worksheet);
                worksheet.Cells.AutoFitColumns();

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;
                
                string excelName = $"{fileName}_{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
            }
        }
    }
}
