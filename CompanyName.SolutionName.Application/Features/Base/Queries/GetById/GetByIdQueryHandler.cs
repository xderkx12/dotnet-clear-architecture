using Ardalis.Result;
using CompanyName.SolutionName.Application.Common.Interfaces.Services;
using CompanyName.SolutionName.Application.Common.Models;
using MediatR;

namespace CompanyName.SolutionName.Application.Features.Base.Queries.GetById
{
    internal class GetByIdQueryHandler<TId, TReadDto>(
        IReadService<TId, TReadDto> readService
        ) : IRequestHandler<GetByIdQuery<TId, TReadDto>, Result<GetByIdQueryResponse<TId, TReadDto>>>
        where TId : IComparable<TId>
        where TReadDto : BaseDTO<TId>

    {
        public async Task<Result<GetByIdQueryResponse<TId, TReadDto>>> Handle(GetByIdQuery<TId, TReadDto> request, CancellationToken cancellationToken)
        {
            try
            {
                var id = request.id;

                var result = await readService.GetByIdAsync(id);
                return Result<GetByIdQueryResponse<TId, TReadDto>>.Success(new(result));
            }
            catch (Exception ex)
            {
                return Result<GetByIdQueryResponse<TId, TReadDto>>.Error(ex.Message);
            }
        }
    }
}
