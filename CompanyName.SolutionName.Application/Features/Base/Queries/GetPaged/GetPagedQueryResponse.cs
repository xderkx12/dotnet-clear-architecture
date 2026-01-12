using CompanyName.SolutionName.Application.Common.Models;

namespace CompanyName.SolutionName.Application.Features.Base.Queries.GetPaged
{
    public sealed record GetPagedQueryResponse<TId, TReadDto>(
        ICollection<TReadDto> Items,
        int TotalCount,
        int PageNumber,
        int PageSize
    )
        where TId : IComparable<TId>
        where TReadDto : BaseDTO<TId>;
}
