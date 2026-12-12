
using TechXpress.Data;
using TechXpress.Data.Entities;
using TechXpress.Data.Repositories;
using TechXpress.Services.Interfaces;

namespace TechXpress.Services.Implementations
{
    // تنفيذ العمليات الخاصة بإدارة تصنيفات المتجر
    public class CategoryService : ICategoryService
    {
        // استخدام UnitOfWork للوصول إلى Repository الخاص بالتصنيفات
        private readonly IUnitOfWork _unitOfWork;

        // استقبال UnitOfWork من نظام Dependency Injection
        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // جلب جميع التصنيفات مع المنتجات المرتبطة بها
        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _unitOfWork.Categories
                .GetCategoriesWithProductsAsync();
        }

        // البحث عن تصنيف باستخدام رقمه
        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await _unitOfWork.Categories.GetByIdAsync(id);
        }

        // إضافة تصنيف جديد إلى قاعدة البيانات
        public async Task AddCategoryAsync(Category category)
        {
            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();
        }

        // تعديل بيانات التصنيف وحفظ التغييرات
        public async Task UpdateCategoryAsync(Category category)
        {
            _unitOfWork.Categories.Update(category);
            await _unitOfWork.SaveChangesAsync();
        }

        // حذف التصنيف إذا كان موجودًا
        public async Task DeleteCategoryAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category != null)
            {
                _unitOfWork.Categories.Delete(category);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}
