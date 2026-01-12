using CompanyName.SolutionName.Application.Common.Models;

namespace CompanyName.SolutionName.Application.Common.Interfaces.Services
{
    public interface ICreateService<TId, TReadDto, TCreateDto>
        where TId : IComparable<TId>
        where TReadDto : BaseDTO<TId>
        where TCreateDto: class
    {
        Task<TReadDto> CreateAsync(TCreateDto dto);
    }
}
