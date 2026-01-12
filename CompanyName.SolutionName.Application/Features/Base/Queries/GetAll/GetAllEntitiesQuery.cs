using Ardalis.Result;
using CompanyName.SolutionName.Application.Common.Models;
using MediatR;

namespace CompanyName.SolutionName.Application.Features.Base.Queries.GetAll
{
    public sealed record GetAllEntitiesQuery<TId, TReadDto>()
        : IRequest<Result<GetAllEntitiesQueryResponse<TId, TReadDto>>>
        where TId : IComparable<TId>
        where TReadDto : BaseDTO<TId>;
}
