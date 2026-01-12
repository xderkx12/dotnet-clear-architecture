using Ardalis.Result;
using CompanyName.SolutionName.Application.Common.Interfaces.Services;
using CompanyName.SolutionName.Application.Common.Models;
using CompanyName.SolutionName.Application.Features.Base.Commands.Create;
using MediatR;

namespace CompanyName.SolutionName.Application.Features.Base.Create
{
    internal class CreateEntityCommandHandler<TId, TReadDto, TCreateDto>(
        ICreateService<TId, TReadDto, TCreateDto> createService
        )
        : IRequestHandler<CreateEntityCommand<TId, TReadDto, TCreateDto>, Result<CreateEntityCommandResponse<TId, TReadDto>>>
        where TId : IComparable<TId>
        where TCreateDto : class
        where TReadDto : BaseDTO<TId>
    {
        public async Task<Result<CreateEntityCommandResponse<TId, TReadDto>>> Handle(CreateEntityCommand<TId, TReadDto, TCreateDto> request, CancellationToken cancellationToken)
        {
            try
            {
                var createDto = request.CreateDto;
                var result = await createService.CreateAsync(createDto);

                return Result<CreateEntityCommandResponse<TId, TReadDto>>.Success(new(result));
            }
            catch (Exception ex)
            {
                return Result<CreateEntityCommandResponse<TId, TReadDto>>.Error(ex.Message);
            }
        }
    }
}