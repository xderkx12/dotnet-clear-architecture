using CompanyName.SolutionName.Application.Common.Models;

namespace CompanyName.SolutionName.Application.Common.Interfaces.Services
{
    internal interface IUpdateService<TId, TUpdateDto>
        where TId : IComparable<TId>
        where TUpdateDto : BaseDTO<TId>
    {
        Task UpdateAsync(TUpdateDto dto);
    }
}
