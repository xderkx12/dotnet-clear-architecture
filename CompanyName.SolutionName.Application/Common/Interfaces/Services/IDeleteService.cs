using CompanyName.SolutionName.Domain.Entities;

namespace CompanyName.SolutionName.Application.Common.Interfaces.Services
{
    internal interface IDeleteService<TId, TEntity>
        where TId : IComparable<TId>
        where TEntity : BaseEntity<TId>
    {
        Task DeleteAsync(TId id);
    }
}
