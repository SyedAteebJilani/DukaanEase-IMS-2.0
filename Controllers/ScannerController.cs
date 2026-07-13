using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DukaanEase.Controllers
{
    [Authorize(Roles = "Admin,Cashier")]
    public class ScannerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
