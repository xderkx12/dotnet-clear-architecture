using Ardalis.Result;
using CompanyName.SolutionName.Application.Common.Models;
using MediatR;

namespace CompanyName.SolutionName.Application.Features.Base.Commands.Update
{
    public sealed record UpdateEntityCommand<TId, TUpdateDto>(TUpdateDto UpdateDto) 
        : IRequest<Result<UpdateEntityCommandResponse>>
        where TId : IComparable<TId>
        where TUpdateDto : BaseDTO<TId>;
}
