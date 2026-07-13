using DukaanEase.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DukaanEase.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<IEnumerable<Product>> GetAllWithDetailsAsync();
        Task<Product> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<Product>> GetLowStockProductsAsync();
    }
}
