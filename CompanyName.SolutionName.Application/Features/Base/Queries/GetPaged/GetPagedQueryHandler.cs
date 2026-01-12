using Ardalis.Result;
using CompanyName.SolutionName.Application.Common.Interfaces.Services;
using CompanyName.SolutionName.Application.Common.Models;
using MediatR;

namespace CompanyName.SolutionName.Application.Features.Base.Queries.GetPaged
{
    internal class GetPagedQueryHandler<TId, TReadDto>(
        IReadService<TId, TReadDto> readService
        ) : IRequestHandler<GetPagedQuery<TId, TReadDto>, Result<GetPagedQueryResponse<TId, TReadDto>>>
        where TId : IComparable<TId>
        where TReadDto : BaseDTO<TId>
    {
        public async Task<Result<GetPagedQueryResponse<TId, TReadDto>>> Handle(GetPagedQuery<TId, TReadDto> request, CancellationToken cancellationToken)
        {
            try
            {
                var pageNumber = request.PageNumber;
                var pageSize = request.PageSize;

                var (items, totalCount) = await readService.GetPagedAsync(pageNumber, pageSize);

                var response = new GetPagedQueryResponse<TId, TReadDto>(
                    Items: items,
                    TotalCount: totalCount,
                    PageNumber: pageNumber,
                    PageSize: pageSize
                );

                return Result<GetPagedQueryResponse<TId, TReadDto>>.Success(response);
            }
            catch (Exception ex)
            {
                return Result<GetPagedQueryResponse<TId, TReadDto>>.Error(ex.Message);
            }
        }
    }
}
