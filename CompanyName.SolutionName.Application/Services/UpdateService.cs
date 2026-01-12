using CompanyName.SolutionName.Application.Common.Interfaces.Repositories;
using CompanyName.SolutionName.Application.Common.Interfaces.Services;
using CompanyName.SolutionName.Application.Common.Models;
using CompanyName.SolutionName.Domain.Entities;
using AutoMapper;

namespace CompanyName.SolutionName.Application.Services
{
    internal class UpdateService<TId, TEntity, TUpdateDto>(
        IRepository<TId, TEntity> repository,
        IMapper mapper
        ) : IUpdateService<TId, TUpdateDto>
        where TId : IComparable<TId>
        where TUpdateDto : BaseDTO<TId>
        where TEntity : BaseEntity<TId>
    {
        public async Task UpdateAsync(TUpdateDto dto)
        {
            var existing = await repository.GetByIdAsync(dto.Id!)
                ?? throw new KeyNotFoundException($"{typeof(TEntity).Name} not found");
            mapper.Map(dto, existing);

            await repository.UpdateAsync(existing);
        }
    }
}
