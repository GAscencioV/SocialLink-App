using SocialLink.Core.Domain.Commons;
using System.Linq.Expressions;

namespace SocialLink.Core.Domain.Interfaces
{
    public interface IBaseRepository<TEntity> where TEntity : AuditableBaseEntity 
    {
        Task<ICollection<TEntity>> GetAllAsync();

        Task<ICollection<TEntity>> GetAsync(Expression<Func<TEntity, bool>> predicate);

        Task<ICollection<TEntity>> GetAsync(Expression<Func<TEntity, bool>> predicate = null,
                                       Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
                                       string includeString = null,
                                       bool disableTracking = true);

        Task<ICollection<TEntity>> GetAsync(Expression<Func<TEntity, bool>> predicate = null,
                                       Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
                                       List<Expression<Func<TEntity, object>>> includes = null,
                                       bool disableTracking = true);


        Task<TEntity> GetByIdAsync(string id);

        Task<TEntity> CreateAsync(TEntity entity);

        Task<TEntity> UpdateAsync(TEntity entity);

        Task DeleteAsync(TEntity entity);
    }
}
