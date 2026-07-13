using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DukaanEase.Data;
using DukaanEase.Models;
using Microsoft.EntityFrameworkCore;

namespace DukaanEase.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Product>> GetAllWithDetailsAsync()
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .ToListAsync();
        }

        public async Task<Product> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Product>> GetLowStockProductsAsync()
        {
            return await _dbSet
                .Where(p => p.StockQuantity <= p.LowStockThreshold)
                .Include(p => p.Category)
                .ToListAsync();
        }
    }
}
