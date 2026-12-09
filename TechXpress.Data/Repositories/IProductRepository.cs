using System.Collections.Generic;
using System.Threading.Tasks;
using TechXpress.Data.Entities;

namespace TechXpress.Data.Repositories
{
    // واجهة تحدد العمليات الخاصة بالتعامل مع المنتجات
    // وترث العمليات العامة من IGenericRepository
    public interface IProductRepository : IGenericRepository<Product>
    {
        // جلب المنتجات مع بيانات التصنيف المرتبط بكل منتج
        Task<IEnumerable<Product>> GetProductsWithCategoryAsync();
    }
}