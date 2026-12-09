using System.Threading.Tasks;

namespace TechXpress.Data.Repositories
{
    // واجهة وحدة العمل المسؤولة عن تنظيم عمليات الوصول للبيانات
    public interface IUnitOfWork
    {
        // الوصول إلى المستودع العام لأي كيان
        IGenericRepository<T> Repository<T>() where T : class;

        // الوصول إلى المستودعات المتخصصة
        IProductRepository Products { get; }
        ICategoryRepository Categories { get; }

        // حفظ جميع التغييرات في قاعدة البيانات
        Task<int> SaveChangesAsync();
    }
}