using CompanyName.SolutionName.Application.Common.Interfaces.Repositories;
using CompanyName.SolutionName.Application.Common.Interfaces.Services;
using CompanyName.SolutionName.Application.Common.Models;
using CompanyName.SolutionName.Domain.Entities;
using AutoMapper;

namespace CompanyName.SolutionName.Application.Services
{
    internal class ReadService<TId, TEntity, TReadDto>(
        IRepository<TId, TEntity> repository,
        IMapper mapper
        ) : IReadService<TId, TReadDto>
        where TId : IComparable<TId>
        where TReadDto : BaseDTO<TId>
        where TEntity : BaseEntity<TId>
    {
        public async Task<ICollection<TReadDto>> GetAllAsync()
        {
            var entities = await repository.GetAllAsync();
            return mapper.Map<ICollection<TReadDto>>(entities);
        }

        public async Task<(ICollection<TReadDto> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize)
        {
            var (entities, totalCount) = await repository.GetPagedAsync(pageNumber, pageSize);
            var dtos = mapper.Map<ICollection<TReadDto>>(entities);
            return (dtos, totalCount);
        }

        public async Task<TReadDto> GetByIdAsync(TId id)
        {
            var entity = await repository.GetByIdAsync(id);
            return mapper.Map<TReadDto>(entity);
        }
    }
}
