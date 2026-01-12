using Ardalis.Result;
using CompanyName.SolutionName.Domain.Entities;
using MediatR;

namespace CompanyName.SolutionName.Application.Features.Base.Commands.Delete
{
    public sealed record DeleteEntityCommand<TId, TEntity>(TId Id) 
        : IRequest<Result<DeleteEntityCommandResponse>>
        where TId: IComparable<TId>
        where TEntity: BaseEntity<TId>;
}
