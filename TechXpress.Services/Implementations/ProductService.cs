
using TechXpress.Data;
using TechXpress.Data.Entities;
using TechXpress.Data.Repositories;
using TechXpress.Services.Interfaces;

namespace TechXpress.Services.Implementations
{
    // تنفيذ العمليات الخاصة بإدارة المنتجات
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // جلب جميع المنتجات
        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _unitOfWork.Products.GetProductsWithCategoryAsync();
        }

        // جلب منتج باستخدام رقمه
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _unitOfWork.Products.GetByIdAsync(id);
        }

        // إضافة منتج جديد
        public async Task AddProductAsync(Product product)
        {
            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();
        }

        // تعديل بيانات منتج
        public async Task UpdateProductAsync(Product product)
        {
            _unitOfWork.Products.Update(product);
            await _unitOfWork.SaveChangesAsync();
        }

        // حذف منتج
        public async Task DeleteProductAsync(int id)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);

            if (product != null)
            {
                _unitOfWork.Products.Delete(product);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}
