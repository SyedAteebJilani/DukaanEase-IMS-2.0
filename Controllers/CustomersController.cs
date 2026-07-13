using System.Linq;
using System.Threading.Tasks;
using DukaanEase.Models;
using DukaanEase.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DukaanEase.Data;

namespace DukaanEase.Controllers
{
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : Controller
    {
        private readonly IRepository<Customer> _customerRepository;
        private readonly AppDbContext _context; // For advanced queries in Profile

        public CustomersController(IRepository<Customer> customerRepository, AppDbContext context)
        {
            _customerRepository = customerRepository;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _customerRepository.GetAllAsync();
            return View(customers);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            ModelState.Remove("Sales");
            customer.Phone ??= "";
            customer.Email ??= "";

            if (ModelState.IsValid)
            {
                await _customerRepository.AddAsync(customer);
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            if (id != customer.Id) return NotFound();

            ModelState.Remove("Sales");
            customer.Phone ??= "";
            customer.Email ??= "";

            if (ModelState.IsValid)
            {
                await _customerRepository.UpdateAsync(customer);
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        public async Task<IActionResult> Details(int id)
        {
            var customer = await _context.Customers
                .Include(c => c.Sales)
                .FirstOrDefaultAsync(c => c.Id == id);
                
            if (customer == null) return NotFound();

            ViewBag.TotalVisits = customer.Sales?.Count ?? 0;
            ViewBag.TotalSpend = customer.Sales?.Sum(s => s.TotalAmount) ?? 0;
            
            // Order by date descending
            if (customer.Sales != null)
            {
                customer.Sales = customer.Sales.OrderByDescending(s => s.SaleDate).ToList();
            }

            return View(customer);
        }
    }
}
