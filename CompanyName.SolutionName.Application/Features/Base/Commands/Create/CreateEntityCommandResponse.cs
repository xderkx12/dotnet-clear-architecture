using CompanyName.SolutionName.Application.Common.Models;

namespace CompanyName.SolutionName.Application.Features.Base.Commands.Create
{
    public sealed record CreateEntityCommandResponse<TId, TReadDto>(TReadDto ReadDto)
        where TId : IComparable<TId>
        where TReadDto : BaseDTO<TId>;
}
