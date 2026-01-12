using CompanyName.SolutionName.Application.Common.Models;

namespace CompanyName.SolutionName.Application.Features.Base.Queries.GetById
{
    public sealed record GetByIdQueryResponse<TId, TReadDto>(TReadDto readDto)
        where TId : IComparable<TId>
        where TReadDto : BaseDTO<TId>;
}
