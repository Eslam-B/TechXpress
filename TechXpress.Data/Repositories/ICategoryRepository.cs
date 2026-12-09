using System.Collections.Generic;
using System.Threading.Tasks;
using TechXpress.Data.Entities;

namespace TechXpress.Data.Repositories
{
    // واجهة تحدد العمليات المتخصصة الخاصة بالتصنيفات
    // وترث العمليات العامة من IGenericRepository
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        // جلب التصنيفات مع المنتجات التابعة لكل تصنيف
        Task<IEnumerable<Category>> GetCategoriesWithProductsAsync();
    }
}
