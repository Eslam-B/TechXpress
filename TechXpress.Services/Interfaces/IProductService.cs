
using System.Collections.Generic;
using System.Threading.Tasks;
using TechXpress.Data.Entities;

namespace TechXpress.Services.Interfaces
{
    // واجهة تحدد العمليات المتاحة للتعامل مع المنتجات
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();

        Task<Product?> GetProductByIdAsync(int id);

        Task AddProductAsync(Product product);

        Task UpdateProductAsync(Product product);

        Task DeleteProductAsync(int id);
    }
}
