using CompanyName.SolutionName.Domain.Entities;

namespace CompanyName.SolutionName.Application.Common.Interfaces.Repositories
{
    public interface IRepository<TId, TEntity>
        where TEntity : BaseEntity<TId>
        where TId : IComparable<TId>
    {
        Task<TEntity?> GetByIdAsync(TId id);
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<(ICollection<TEntity> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize);
        Task<TEntity> AddAsync(TEntity entity);
        Task UpdateAsync(TEntity entity);
        Task DeleteAsync(TId id);
        Task SaveChangesAsync();
    }
}
