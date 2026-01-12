using CompanyName.SolutionName.Application.Common.Interfaces.Repositories;
using CompanyName.SolutionName.Application.Common.Interfaces.Services;
using CompanyName.SolutionName.Domain.Entities;

namespace CompanyName.SolutionName.Application.Services
{
    internal class DeleteService<TId, TEntity>(
        IRepository<TId, TEntity> repository
        ) : IDeleteService<TId, TEntity>
        where TId : IComparable<TId>
        where TEntity : BaseEntity<TId>
    {
        public async Task DeleteAsync(TId id)
            => await repository.DeleteAsync(id);
    }
}
