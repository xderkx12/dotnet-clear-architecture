using Ardalis.Result;
using CompanyName.SolutionName.Application.Common.Interfaces.Services;
using CompanyName.SolutionName.Application.Common.Models;
using MediatR;

namespace CompanyName.SolutionName.Application.Features.Base.Commands.Update
{
    internal class UpdateEntityCommandHandler<TId, TUpdateDto>(
        IUpdateService<TId, TUpdateDto> updateService
        ) : IRequestHandler<UpdateEntityCommand<TId, TUpdateDto>, Result<UpdateEntityCommandResponse>>
        where TId : IComparable<TId>
        where TUpdateDto : BaseDTO<TId>
    {
        public async Task<Result<UpdateEntityCommandResponse>> Handle(UpdateEntityCommand<TId, TUpdateDto> request, CancellationToken cancellationToken)
        {
            try
            {
                var updateDto = request.UpdateDto;
                await updateService.UpdateAsync(updateDto);

                return Result<UpdateEntityCommandResponse>.Success(new());
            }
            catch (Exception ex)
            {
                return Result<UpdateEntityCommandResponse>.Error(ex.Message);
            }
        }
    }
}
