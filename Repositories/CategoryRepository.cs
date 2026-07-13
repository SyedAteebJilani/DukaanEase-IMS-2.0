using DukaanEase.Data;
using DukaanEase.Models;

namespace DukaanEase.Repositories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }
    }
}
