using CompanyName.SolutionName.Application.Common.Models;

namespace CompanyName.SolutionName.Application.Common.Interfaces.Services
{
    internal interface IReadService<TId, TReadDto>
        where TId : IComparable<TId>
        where TReadDto : BaseDTO<TId>
    {
        Task<ICollection<TReadDto>> GetAllAsync();
        Task<(ICollection<TReadDto> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize);
        Task<TReadDto> GetByIdAsync(TId id);
    }
}
