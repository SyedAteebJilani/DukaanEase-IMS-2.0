using System.Threading.Tasks;
using DukaanEase.Models;
using DukaanEase.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DukaanEase.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SuppliersController : Controller
    {
        private readonly IRepository<Supplier> _repository;

        public SuppliersController(IRepository<Supplier> repository)
        {
            _repository = repository;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _repository.GetAllAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Supplier supplier)
        {
            ModelState.Remove("Products");
            supplier.ContactPerson ??= "";
            supplier.Phone ??= "";
            supplier.Email ??= "";
            supplier.Address ??= "";

            if (ModelState.IsValid)
            {
                await _repository.AddAsync(supplier);
                return RedirectToAction(nameof(Index));
            }
            return View(supplier);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var supplier = await _repository.GetByIdAsync(id);
            if (supplier == null) return NotFound();
            return View(supplier);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Supplier supplier)
        {
            if (id != supplier.Id) return NotFound();

            ModelState.Remove("Products");
            supplier.ContactPerson ??= "";
            supplier.Phone ??= "";
            supplier.Email ??= "";
            supplier.Address ??= "";

            if (ModelState.IsValid)
            {
                await _repository.UpdateAsync(supplier);
                return RedirectToAction(nameof(Index));
            }
            return View(supplier);
        }
    }
}
