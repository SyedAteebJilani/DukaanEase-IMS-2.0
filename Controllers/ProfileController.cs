using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Claims;
using System.Threading.Tasks;
using DukaanEase.Data;
using DukaanEase.Services;
using DukaanEase.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DukaanEase.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;
        private readonly AuthService _authService;
        private readonly IWebHostEnvironment _env;

        public ProfileController(AppDbContext context, AuthService authService, IWebHostEnvironment env)
        {
            _context = context;
            _authService = authService;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            var model = new ProfileViewModel
            {
                Username = user.Username,
                Name = user.Name,
                Email = user.Email,
                ShopName = user.ShopName,
                ProfilePicPath = user.ProfilePicPath
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            user.Name = model.Name;
            user.Email = model.Email;
            user.ShopName = model.ShopName;

            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                byte[] salt = _authService.GenerateSalt();
                user.Salt = Convert.ToBase64String(salt);
                user.PasswordHash = _authService.HashPassword(model.NewPassword, salt);
            }

            if (model.ProfilePic != null && model.ProfilePic.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "profiles");
                Directory.CreateDirectory(uploadsFolder);
                
                var ext = Path.GetExtension(model.ProfilePic.FileName);
                var fileName = $"user_{user.Id}_{DateTime.Now.Ticks}{ext}";
                var filePath = Path.Combine(uploadsFolder, fileName);
                
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ProfilePic.CopyToAsync(stream);
                }
                user.ProfilePicPath = $"/uploads/profiles/{fileName}";
            }

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            // Refresh Claims Identity
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("ShopName", user.ShopName ?? ""),
                new Claim("FullName", user.Name ?? ""),
                new Claim("ProfilePicPath", user.ProfilePicPath ?? "")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                new AuthenticationProperties { IsPersistent = true });

            TempData["Success"] = "Profile updated successfully!";
            return RedirectToAction("Index");
        }
    }
}
