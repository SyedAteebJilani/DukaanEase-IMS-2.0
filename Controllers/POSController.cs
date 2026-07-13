using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using DukaanEase.Data;
using DukaanEase.Models;
using DukaanEase.Repositories;
using DukaanEase.Services;
using DukaanEase.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DukaanEase.Controllers
{
    [Authorize(Roles = "Admin,Cashier")]
    public class POSController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly IRepository<Customer> _customerRepository;
        private readonly AppDbContext _context;
        private readonly IQRCodeFactory _qrCodeFactory;

        public POSController(IProductRepository productRepository, 
                             IRepository<Customer> customerRepository,
                             AppDbContext context,
                             IQRCodeFactory qrCodeFactory)
        {
            _productRepository = productRepository;
            _customerRepository = customerRepository;
            _context = context;
            _qrCodeFactory = qrCodeFactory;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Customers = await _customerRepository.GetAllAsync();
            ViewBag.Products = await _productRepository.GetAllAsync();
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetProduct(string code)
        {
            Product product = null;

            if (!string.IsNullOrEmpty(code))
            {
                if (code.StartsWith("PRODUCT:"))
                {
                    if (int.TryParse(code.Split(':')[1], out int id))
                    {
                        product = await _productRepository.GetByIdAsync(id);
                    }
                }
                else
                {
                    product = await _context.Products.FirstOrDefaultAsync(p => p.ManufacturerBarcode == code);
                    if (product == null && int.TryParse(code, out int id))
                    {
                        product = await _productRepository.GetByIdAsync(id);
                    }
                }
            }

            if (product == null) return NotFound();

            return Json(new {
                id = product.Id,
                name = product.Name,
                price = product.SellingPrice,
                stock = product.StockQuantity
            });
        }

        [HttpPost]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
        {
            if (request == null || request.Items == null || !request.Items.Any())
                return BadRequest("Cart is empty.");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var cashierIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                int cashierId = int.Parse(cashierIdClaim ?? "0");

                var sale = new Sale
                {
                    SaleDate = DateTime.UtcNow,
                    CashierId = cashierId,
                    CustomerId = request.CustomerId,
                    TotalAmount = 0,
                    ReceiptQRCodePath = "" // Bypass DB NOT NULL constraint temporarily
                };
                
                _context.Sales.Add(sale);
                await _context.SaveChangesAsync(); // to get SaleId

                decimal totalSellingPrice = 0;
                decimal totalBuyingPrice = 0;

                foreach (var item in request.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null) throw new Exception($"Product {item.ProductId} not found.");
                    
                    if (product.StockQuantity < item.Quantity)
                        throw new Exception($"Insufficient stock for {product.Name}. Available: {product.StockQuantity}");

                    product.StockQuantity -= item.Quantity;
                    _context.Products.Update(product);

                    decimal subTotal = product.SellingPrice * item.Quantity;
                    totalSellingPrice += subTotal;
                    totalBuyingPrice += (product.BuyingPrice * item.Quantity);

                    var saleItem = new SaleItem
                    {
                        SaleId = sale.Id,
                        ProductId = product.Id,
                        Quantity = item.Quantity,
                        UnitPrice = product.SellingPrice,
                        SubTotal = subTotal
                    };
                    _context.SaleItems.Add(saleItem);
                }

                decimal maxDiscountAllowed = totalSellingPrice - totalBuyingPrice;
                if (request.DiscountAmount > maxDiscountAllowed)
                {
                    await transaction.RollbackAsync();
                    return Json(new { success = false, message = $"Discount cannot exceed profit margin. Maximum allowed discount is PKR {maxDiscountAllowed:N2}." });
                }

                decimal finalTotal = totalSellingPrice - request.DiscountAmount;

                sale.TotalAmount = finalTotal;
                sale.DiscountAmount = request.DiscountAmount;
                sale.ReceiptQRCodePath = _qrCodeFactory.CreateReceiptQR(sale.Id);
                _context.Sales.Update(sale);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Json(new { success = true, saleId = sale.Id, receiptQr = sale.ReceiptQRCodePath, total = finalTotal });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
