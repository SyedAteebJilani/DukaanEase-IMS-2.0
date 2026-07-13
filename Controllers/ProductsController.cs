using System.Threading.Tasks;
using DukaanEase.Models;
using DukaanEase.Repositories;
using DukaanEase.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DukaanEase.Controllers
{
    [Authorize(Roles = "Admin,Cashier")]
    public class ProductsController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IRepository<Supplier> _supplierRepository;
        private readonly IQRCodeFactory _qrCodeFactory;

        public ProductsController(IProductRepository productRepository, 
                                  ICategoryRepository categoryRepository,
                                  IRepository<Supplier> supplierRepository,
                                  IQRCodeFactory qrCodeFactory)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _supplierRepository = supplierRepository;
            _qrCodeFactory = qrCodeFactory;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAllWithDetailsAsync();
            return View(products);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            await PopulateDropDowns();
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, string CategoryInput)
        {
            ModelState.Remove("Category");
            ModelState.Remove("Supplier");
            ModelState.Remove("SaleItems");
            ModelState.Remove("PurchaseOrderItems");
            ModelState.Remove("CategoryId");
            ModelState.Remove("QRCodeImagePath");

            if (!string.IsNullOrEmpty(CategoryInput))
            {
                if (int.TryParse(CategoryInput, out int catId))
                {
                    product.CategoryId = catId;
                }
                else
                {
                    var newCat = new Category { Name = CategoryInput, Description = "Auto-generated" };
                    await _categoryRepository.AddAsync(newCat);
                    product.CategoryId = newCat.Id;
                }
            }

            if (ModelState.IsValid)
            {
                // Set temporary dummy value to bypass DB NOT NULL constraint
                product.QRCodeImagePath = "";
                product.CompanyBrand ??= "";
                
                await _productRepository.AddAsync(product);
                // After adding, generate QR and update
                product.QRCodeImagePath = _qrCodeFactory.CreateProductQR(product.Id);
                await _productRepository.UpdateAsync(product);
                
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropDowns();
            return View(product);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();
            
            await PopulateDropDowns();
            return View(product);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, string CategoryInput)
        {
            if (id != product.Id) return NotFound();

            ModelState.Remove("Category");
            ModelState.Remove("Supplier");
            ModelState.Remove("SaleItems");
            ModelState.Remove("PurchaseOrderItems");
            ModelState.Remove("CategoryId");
            ModelState.Remove("QRCodeImagePath");

            if (!string.IsNullOrEmpty(CategoryInput))
            {
                if (int.TryParse(CategoryInput, out int catId))
                {
                    product.CategoryId = catId;
                }
                else
                {
                    var newCat = new Category { Name = CategoryInput, Description = "Auto-generated" };
                    await _categoryRepository.AddAsync(newCat);
                    product.CategoryId = newCat.Id;
                }
            }

            if (ModelState.IsValid)
            {
                var existing = await _productRepository.GetByIdAsync(id);
                if (existing == null) return NotFound();

                existing.Name = product.Name;
                existing.CompanyBrand = product.CompanyBrand;
                existing.CategoryId = product.CategoryId;
                existing.SupplierId = product.SupplierId;
                existing.BuyingPrice = product.BuyingPrice;
                existing.SellingPrice = product.SellingPrice;
                existing.StockQuantity = product.StockQuantity;
                existing.LowStockThreshold = product.LowStockThreshold;

                if (string.IsNullOrEmpty(existing.QRCodeImagePath))
                {
                    existing.QRCodeImagePath = _qrCodeFactory.CreateProductQR(existing.Id);
                }

                await _productRepository.UpdateAsync(existing);
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropDowns();
            return View(product);
        }

        private async Task PopulateDropDowns()
        {
            ViewBag.Categories = new SelectList(await _categoryRepository.GetAllAsync(), "Id", "Name");
            ViewBag.Suppliers = new SelectList(await _supplierRepository.GetAllAsync(), "Id", "CompanyName");
        }
    }
}
