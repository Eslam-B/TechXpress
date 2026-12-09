using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TechXpress.Data.Repositories
{
    // تنفيذ وحدة العمل المسؤولة عن إدارة المستودعات وحفظ التغييرات
    public class UnitOfWork : IUnitOfWork
    {
        // الاتصال بقاعدة البيانات
        private readonly ApplicationDbContext _context;

        // تخزين المستودعات العامة لتجنب إنشائها أكثر من مرة
        private readonly Dictionary<Type, object> _repositories = new();

        // تعريف المستودعات المتخصصة
        private readonly IProductRepository _products;
        private readonly ICategoryRepository _categories;

        // استقبال DbContext من خلال Dependency Injection
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));

            // إنشاء المستودعات المتخصصة باستخدام نفس الاتصال بقاعدة البيانات
            _products = new ProductRepository(_context);
            _categories = new CategoryRepository(_context);
        }

        // إتاحة مستودع المنتجات
        public IProductRepository Products => _products;

        // إتاحة مستودع التصنيفات
        public ICategoryRepository Categories => _categories;

        // إنشاء المستودع العام عند الحاجة وإعادة استخدامه
        public IGenericRepository<T> Repository<T>() where T : class
        {
            var type = typeof(T);

            if (!_repositories.TryGetValue(type, out var repository))
            {
                repository = new GenericRepository<T>(_context);
                _repositories[type] = repository;
            }

            return (IGenericRepository<T>)repository;
        }

        // حفظ جميع التغييرات في قاعدة البيانات
        public Task<int> SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}