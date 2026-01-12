using Ardalis.Result;
using CompanyName.SolutionName.Application.Common.Models;
using CompanyName.SolutionName.Application.Core;

namespace CompanyName.SolutionName.Application.Features.Base.Commands.Create
{
    public sealed record CreateEntityCommand<TId, TReadDto, TCreateDto>(TCreateDto CreateDto)
        : ICommand<Result<CreateEntityCommandResponse<TId, TReadDto>>>
        where TId : IComparable<TId>
        where TCreateDto : class
        where TReadDto : BaseDTO<TId>;
}
