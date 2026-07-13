using System;
using System.Linq;
using System.Threading.Tasks;
using DukaanEase.Data;
using DukaanEase.Models;
using DukaanEase.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DukaanEase.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PurchaseOrdersController : Controller
    {
        private readonly AppDbContext _context;

        public PurchaseOrdersController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var pos = await _context.PurchaseOrders
                .Include(p => p.Supplier)
                .OrderByDescending(p => p.OrderDate)
                .ToListAsync();
            return View(pos);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Suppliers = new SelectList(await _context.Suppliers.ToListAsync(), "Id", "CompanyName");
            ViewBag.Products = await _context.Products.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePOViewModel model)
        {
            if (model == null || model.Items == null || !model.Items.Any())
                return BadRequest("Invalid PO data.");

            decimal total = 0;
            var po = new PurchaseOrder
            {
                SupplierId = model.SupplierId,
                OrderDate = DateTime.UtcNow,
                Status = POStatus.Pending
            };

            _context.PurchaseOrders.Add(po);
            await _context.SaveChangesAsync();

            foreach (var item in model.Items)
            {
                var poItem = new PurchaseOrderItem
                {
                    PurchaseOrderId = po.Id,
                    ProductId = item.ProductId,
                    OrderedQuantity = item.Quantity,
                    ReceivedQuantity = 0,
                    UnitPrice = item.UnitPrice
                };
                total += item.Quantity * item.UnitPrice;
                _context.PurchaseOrderItems.Add(poItem);
            }

            po.TotalAmount = total;
            _context.PurchaseOrders.Update(po);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        public async Task<IActionResult> Details(int id)
        {
            var po = await _context.PurchaseOrders
                .Include(p => p.Supplier)
                .Include(p => p.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (po == null) return NotFound();
            return View(po);
        }

        [HttpGet]
        public async Task<IActionResult> RestockScan(int? productId)
        {
            // If productId is provided from Scanner
            if (productId.HasValue)
            {
                var product = await _context.Products.FindAsync(productId.Value);
                if (product != null)
                {
                    ViewBag.Product = product;
                    // Find open PO items for this product
                    var openPoItems = await _context.PurchaseOrderItems
                        .Include(i => i.PurchaseOrder)
                        .Where(i => i.ProductId == productId.Value && i.PurchaseOrder.Status != POStatus.Received)
                        .ToListAsync();
                    
                    ViewBag.OpenPoItems = openPoItems;
                }
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ReceiveItem(int poItemId, int receivedQty)
        {
            var poItem = await _context.PurchaseOrderItems
                .Include(i => i.PurchaseOrder)
                .ThenInclude(p => p.Items)
                .Include(i => i.Product)
                .FirstOrDefaultAsync(i => i.Id == poItemId);

            if (poItem == null) return NotFound();

            if (receivedQty <= 0 || poItem.ReceivedQuantity + receivedQty > poItem.OrderedQuantity)
            {
                return BadRequest("Invalid receive quantity.");
            }

            poItem.ReceivedQuantity += receivedQty;
            poItem.Product.StockQuantity += receivedQty;
            _context.PurchaseOrderItems.Update(poItem);
            _context.Products.Update(poItem.Product);

            // Recalibrate PO status
            var po = poItem.PurchaseOrder;
            bool allReceived = po.Items.All(i => i.ReceivedQuantity == i.OrderedQuantity);
            bool someReceived = po.Items.Any(i => i.ReceivedQuantity > 0);

            if (allReceived) po.Status = POStatus.Received;
            else if (someReceived) po.Status = POStatus.PartiallyReceived;

            _context.PurchaseOrders.Update(po);
            await _context.SaveChangesAsync();

            return RedirectToAction("RestockScan", new { productId = poItem.ProductId });
        }
    }
}
