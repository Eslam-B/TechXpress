using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechXpress.Data;
using TechXpress.Data.Entities;

namespace TechXpress.Data.Repositories
{
    // مستودع متخصص لإدارة التصنيفات
    // يرث العمليات العامة من GenericRepository
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        // استقبال DbContext من وحدة العمل
        public CategoryRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        // جلب التصنيفات مع المنتجات التابعة لكل تصنيف
        public async Task<IEnumerable<Category>> GetCategoriesWithProductsAsync()
        {
            return await _context.Categories
                .Include(c => c.Products)
                .ToListAsync();
        }
    }
}