using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace TechXpress.Data.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();

        Task<T?> GetByIdAsync(params object[] keyValues);

        Task<IEnumerable<T>> FindAsync(
            Expression<Func<T, bool>> criteria);

        Task AddAsync(T entity);

        void Update(T entity);

        void Delete(T entity);
    }
}
