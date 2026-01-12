using Ardalis.Result;
using CompanyName.SolutionName.Application.Common.Models;
using MediatR;

namespace CompanyName.SolutionName.Application.Features.Base.Queries.GetPaged
{
    public sealed record GetPagedQuery<TId, TReadDto>(
        int PageNumber = 1,
        int PageSize = 20
     ) : IRequest<Result<GetPagedQueryResponse<TId, TReadDto>>>
        where TId : IComparable<TId>
        where TReadDto : BaseDTO<TId>;
}
