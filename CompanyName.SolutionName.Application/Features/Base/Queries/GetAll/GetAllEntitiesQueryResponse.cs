using CompanyName.SolutionName.Application.Common.Models;

namespace CompanyName.SolutionName.Application.Features.Base.Queries.GetAll
{
    public sealed record GetAllEntitiesQueryResponse<TId, TReadDto>(ICollection<TReadDto> ReadDtos)
        where TId : IComparable<TId>
        where TReadDto : BaseDTO<TId>;
}
