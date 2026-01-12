using Ardalis.Result;
using CompanyName.SolutionName.Application.Common.Models;
using MediatR;

namespace CompanyName.SolutionName.Application.Features.Base.Queries.GetById
{
    public sealed record GetByIdQuery<TId, TReadDto>(
        TId id
        ) : IRequest<Result<GetByIdQueryResponse<TId, TReadDto>>>
        where TId : IComparable<TId>
        where TReadDto : BaseDTO<TId>;
}
