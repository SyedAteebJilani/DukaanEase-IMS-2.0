using DukaanEase.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using OfficeOpenXml;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<DukaanEase.Services.AuthService>();
builder.Services.AddScoped<DukaanEase.Repositories.ICategoryRepository, DukaanEase.Repositories.CategoryRepository>();
builder.Services.AddScoped<DukaanEase.Repositories.IProductRepository, DukaanEase.Repositories.ProductRepository>();
builder.Services.AddScoped(typeof(DukaanEase.Repositories.IRepository<>), typeof(DukaanEase.Repositories.Repository<>));
builder.Services.AddScoped<DukaanEase.Services.IQRCodeFactory, DukaanEase.Services.QRCodeFactory>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/AccessDenied";
    });

// Configure EPPlus LicenseContext
OfficeOpenXml.ExcelPackage.License.SetNonCommercialPersonal("DukaanEase");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
