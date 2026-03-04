
using System.Linq.Expressions;
using SigortaSon.Domain.Entities;


namespace SigortaSon.Application.Abstractions.Repositories
{
    public interface IRepository<T> where T :BaseEntity, new()
    {
        IQueryable<T> GetAll(
          Expression<Func<T, bool>>? expression = null,
          Expression<Func<T, object>>? orderExpression = null,
          int skip = 0,
          int take = 0,
          bool isDescending = false,
          bool isTracking = false,
          bool ignoreQuery = false,
          params string[]? includes
          );

        Task<T> GetByIdAsync(Guid id, params string[] includes);

        Task AddAsync(T entity);
        void Delete(T entity);
        void Update(T entity);

        Task<int> SaveChangesAsync();

        Task<bool> AnyAsync(Expression<Func<T, bool>> expression);
    }
}
