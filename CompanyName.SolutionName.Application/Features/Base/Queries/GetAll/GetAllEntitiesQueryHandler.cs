using Ardalis.Result;
using CompanyName.SolutionName.Application.Common.Interfaces.Services;
using CompanyName.SolutionName.Application.Common.Models;
using MediatR;

namespace CompanyName.SolutionName.Application.Features.Base.Queries.GetAll
{
    internal class GetAllEntitiesQueryHandler<TId, TReadDto>(
        IReadService<TId, TReadDto> readService
        ) : IRequestHandler<GetAllEntitiesQuery<TId, TReadDto>, Result<GetAllEntitiesQueryResponse<TId, TReadDto>>>
        where TId : IComparable<TId>
        where TReadDto : BaseDTO<TId>
    {
        public async Task<Result<GetAllEntitiesQueryResponse<TId, TReadDto>>> Handle(GetAllEntitiesQuery<TId, TReadDto> request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await readService.GetAllAsync();

                return Result<GetAllEntitiesQueryResponse<TId, TReadDto>>.Success(new(result));
            }
            catch (Exception ex)
            {
                return Result<GetAllEntitiesQueryResponse<TId, TReadDto>>.Error(ex.Message);
            }
        }
    }
}
