using CompanyName.SolutionName.Application.Common.Interfaces.Repositories;
using CompanyName.SolutionName.Domain.Entities;
using CompanyName.SolutionName.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyName.SolutionName.Infrastructure.Repositories
{
    internal class BaseRepository<TId, TEntity>(ApplicationDbContext dbContext) : IRepository<TId, TEntity>
        where TId : IComparable<TId>
        where TEntity : BaseEntity<TId>
    {
        protected readonly DbSet<TEntity> _entities = dbContext.Set<TEntity>();

        public async Task<TEntity> AddAsync(TEntity entity)
        {
            var result = await _entities.AddAsync(entity);
            await SaveChangesAsync();
            dbContext.Entry(entity).State = EntityState.Detached;

            return result.Entity;
        }

        public async Task DeleteAsync(TId id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _entities.Remove(entity);
                await SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await _entities.AsNoTracking().ToListAsync();
        }

        public async Task<(ICollection<TEntity> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize)
        {
            var query = _entities.AsNoTracking().OrderBy(e => e.Id);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public Task<TEntity?> GetByIdAsync(TId id)
        {
            var entity = _entities.AsNoTracking().FirstOrDefaultAsync(e => e.Id.Equals(id));

            return entity;
        }

        public async Task UpdateAsync(TEntity entity)
        {
            _entities.Update(entity);
            await SaveChangesAsync();
            dbContext.Entry(entity).State = EntityState.Detached;
        }

        public async Task SaveChangesAsync()
        {
            await dbContext.SaveChangesAsync();
        }
    }
}
