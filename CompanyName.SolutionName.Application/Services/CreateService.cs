using CompanyName.SolutionName.Application.Common.Interfaces.Repositories;
using CompanyName.SolutionName.Application.Common.Interfaces.Services;
using CompanyName.SolutionName.Application.Common.Models;
using CompanyName.SolutionName.Domain.Entities;
using AutoMapper;

namespace CompanyName.SolutionName.Application.Services
{
    internal class CreateService<TId, TEntity, TReadDto, TCreateDto>(
        IRepository<TId, TEntity> repository,
        IMapper mapper
        ) : ICreateService<TId, TReadDto, TCreateDto>
        where TId : IComparable<TId>
        where TReadDto: BaseDTO<TId>
        where TCreateDto : class
        where TEntity : BaseEntity<TId>
    {
        public async Task<TReadDto> CreateAsync(TCreateDto dto)
        {
            var entity = mapper.Map<TEntity>(dto);
            var addedEntity = await repository.AddAsync(entity);
            return mapper.Map<TReadDto>(addedEntity);
        }
    }
}
