
using TechXpress.Data.Entities;

namespace TechXpress.Services.Interfaces
{
    // هذه الواجهة تحدد العمليات المتاحة لإدارة تصنيفات المتجر
    public interface ICategoryService
    {
        // جلب جميع التصنيفات
        Task<IEnumerable<Category>> GetAllCategoriesAsync();

        // جلب تصنيف محدد باستخدام رقمه
        Task<Category?> GetCategoryByIdAsync(int id);

        // إضافة تصنيف جديد
        Task AddCategoryAsync(Category category);

        // تعديل بيانات تصنيف موجود
        Task UpdateCategoryAsync(Category category);

        // حذف تصنيف باستخدام رقمه
        Task DeleteCategoryAsync(int id);
    }
}
