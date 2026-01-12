using Ardalis.Result;
using CompanyName.SolutionName.Application.Common.Interfaces.Services;
using CompanyName.SolutionName.Application.Common.Models;
using CompanyName.SolutionName.Application.Features.Base.Commands.Create;
using CompanyName.SolutionName.Application.Features.Base.Commands.Delete;
using CompanyName.SolutionName.Application.Features.Base.Commands.Update;
using CompanyName.SolutionName.Application.Features.Base.Create;
using CompanyName.SolutionName.Application.Features.Base.Queries.GetAll;
using CompanyName.SolutionName.Application.Features.Base.Queries.GetById;
using CompanyName.SolutionName.Application.Features.Base.Queries.GetPaged;
using CompanyName.SolutionName.Application.Services;
using CompanyName.SolutionName.Domain.Entities;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace CompanyName.SolutionName.Application.Core
{
    public static class ServiceCollectionExtensions
    {
        // ===== ВСПОМОГАТЕЛЬНЫЕ =====

        private static bool IsSubclassOfRawGeneric(this Type toCheck, Type generic)
        {
            while (toCheck != null && toCheck != typeof(object))
            {
                var cur = toCheck.IsGenericType ? toCheck.GetGenericTypeDefinition() : toCheck;
                if (generic == cur)
                    return true;
                toCheck = toCheck.BaseType;
            }
            return false;
        }

        // ======================  CREATE SERVICES  ==========================

        public static void AddCreateServices(this IServiceCollection services)
        {
            var appAssembly = typeof(BaseDTO<>).Assembly;
            var domainAssembly = typeof(BaseEntity<>).Assembly;

            var dtoTypes = appAssembly.GetTypes()
                .Where(t => !t.IsAbstract && t.IsSubclassOfRawGeneric(typeof(BaseDTO<>)))
                .ToArray();

            var createDtoTypes = appAssembly.GetTypes()
                .Where(t => !t.IsAbstract && t.Name.StartsWith("Create"))
                .ToArray();

            var entityTypes = domainAssembly.GetTypes()
                .Where(t => !t.IsAbstract && t.IsSubclassOfRawGeneric(typeof(BaseEntity<>)))
                .ToArray();

            var pairs =
                from entity in entityTypes
                let dto = dtoTypes.FirstOrDefault(d => d.Name == entity.Name + "DTO")
                let createDto = createDtoTypes.FirstOrDefault(cd => cd.Name == "Create" + dto?.Name)
                where dto != null && createDto != null
                select new { Entity = entity, Dto = dto, CreateDto = createDto };

            var serviceGeneric = typeof(CreateService<,,,>);
            var interfaceGeneric = typeof(ICreateService<,,>);

            foreach (var p in pairs)
            {
                var serviceType = serviceGeneric.MakeGenericType(
                    typeof(Guid), p.Entity, p.Dto, p.CreateDto
                );

                var interfaceType = interfaceGeneric.MakeGenericType(
                    typeof(Guid), p.Dto, p.CreateDto
                );

                services.AddScoped(interfaceType, serviceType);
            }
        }

        // ======================  READ SERVICES  ==========================

        public static void AddReadServices(this IServiceCollection services)
        {
            var appAssembly = typeof(BaseDTO<>).Assembly;
            var domainAssembly = typeof(BaseEntity<>).Assembly;

            // Находим DTO, наследуемые от BaseDTO<>
            var readDtoTypes = appAssembly.GetTypes()
                .Where(t => !t.IsAbstract && t.IsSubclassOfRawGeneric(typeof(BaseDTO<>)))
                .ToArray();

            // Находим Entity, наследуемые от BaseEntity<>
            var entityTypes = domainAssembly.GetTypes()
                .Where(t => !t.IsAbstract && t.IsSubclassOfRawGeneric(typeof(BaseEntity<>)))
                .ToArray();

            // Пары Entity ↔ DTO по имени (например: Project ↔ ProjectDTO)
            var pairs =
                from entity in entityTypes
                let dto = readDtoTypes.FirstOrDefault(d => d.Name == entity.Name + "DTO")
                where dto != null
                select new { Entity = entity, Dto = dto };

            var serviceGenericType = typeof(ReadService<,,>);
            var interfaceGenericType = typeof(IReadService<,>);

            foreach (var pair in pairs)
            {
                // ReadService<Guid, Project, ProjectDTO>
                var serviceType = serviceGenericType.MakeGenericType(
                    typeof(Guid), pair.Entity, pair.Dto
                );

                // IReadService<Guid, ProjectDTO>
                var interfaceType = interfaceGenericType.MakeGenericType(
                    typeof(Guid), pair.Dto
                );

                services.AddScoped(interfaceType, serviceType);
            }
        }



        // ======================  UPDATE SERVICES  ==========================

        public static void AddUpdateServices(this IServiceCollection services)
        {
            var appAssembly = typeof(BaseDTO<>).Assembly;
            var domainAssembly = typeof(BaseEntity<>).Assembly;

            var dtoTypes = appAssembly.GetTypes()
                .Where(t => !t.IsAbstract && t.IsSubclassOfRawGeneric(typeof(BaseDTO<>)))
                .ToArray();

            var updateDtoTypes = appAssembly.GetTypes()
                .Where(t => !t.IsAbstract && t.Name.StartsWith("Update"))
                .ToArray();

            var entityTypes = domainAssembly.GetTypes()
                .Where(t => !t.IsAbstract && t.IsSubclassOfRawGeneric(typeof(BaseEntity<>)))
                .ToArray();

            var pairs =
                from entity in entityTypes
                let dto = dtoTypes.FirstOrDefault(d => d.Name == entity.Name + "DTO")
                let updateDto = updateDtoTypes.FirstOrDefault(ud => ud.Name == "Update" + dto?.Name)
                where dto != null && updateDto != null
                select new { Entity = entity, UpdateDto = updateDto };

            var serviceGeneric = typeof(UpdateService<,,>);
            var interfaceGeneric = typeof(IUpdateService<,>);

            foreach (var p in pairs)
            {
                var serviceType = serviceGeneric.MakeGenericType(typeof(Guid), p.Entity, p.UpdateDto);
                var interfaceType = interfaceGeneric.MakeGenericType(typeof(Guid), p.UpdateDto);

                services.AddScoped(interfaceType, serviceType);
            }
        }

        // ======================  DELETE SERVICES  ==========================

        public static void AddDeleteServices(this IServiceCollection services)
        {
            var domainAssembly = typeof(BaseEntity<>).Assembly;

            // Находим все сущности
            var entityTypes = domainAssembly.GetTypes()
                .Where(t => !t.IsAbstract && !t.IsInterface &&
                            t.IsSubclassOfRawGeneric(typeof(BaseEntity<>)))
                .ToArray();

            var serviceGenericType = typeof(DeleteService<,>);
            var interfaceGenericType = typeof(IDeleteService<,>);

            foreach (var entityType in entityTypes)
            {
                // Генерируем сервис DeleteService<Guid, Entity>
                var serviceType = serviceGenericType.MakeGenericType(typeof(Guid), entityType);
                var interfaceType = interfaceGenericType.MakeGenericType(typeof(Guid), entityType);

                services.AddScoped(interfaceType, serviceType);
            }
        }


        // ======================  CREATE HANDLERS  ==========================

        public static void AddMediatRCreateHandlers(this IServiceCollection services)
        {
            var assembly = Assembly.GetAssembly(typeof(ServiceCollectionExtensions));
            var pairs = GetDtoPairs(assembly, "CompanyName.SolutionName.Application.Common.Models", "Create");

            var handlerGenericType = typeof(CreateEntityCommandHandler<,,>);
            var commandGenericType = typeof(CreateEntityCommand<,,>);
            var responseGenericType = typeof(Result<>);

            foreach (var pair in pairs)
            {
                RegisterHandler(
                    services,
                    handlerGenericType,
                    commandGenericType,
                    responseGenericType,
                    typeof(Guid),
                    pair.T2,
                    pair.T3
                );
            }
        }

        // ======================  READ HANDLERS  ==========================

        public static void AddMediatRGetAllHandlers(this IServiceCollection services)
        {
            var appAssembly = typeof(BaseDTO<>).Assembly;
            var domainAssembly = typeof(BaseEntity<>).Assembly;
            if (appAssembly == null || domainAssembly == null) return;

            // Все типы сущностей
            var entityTypes = domainAssembly.GetTypes()
                .Where(t => !t.IsAbstract && !t.IsInterface &&
                            t.IsSubclassOfRawGeneric(typeof(BaseEntity<>)))
                .ToArray();

            // Выбираем только "read" DTO: наследники BaseDTO<>, имя оканчивается на "DTO", 
            // и не начинается с Create/Update (отсекаем CreateXxxDTO/UpdateXxxDTO)
            var candidateReadDtoTypes = appAssembly.GetTypes()
                .Where(t => !t.IsAbstract && !t.IsInterface &&
                            t.IsSubclassOfRawGeneric(typeof(BaseDTO<>)) &&
                            t.Name.EndsWith("DTO") &&
                            !t.Name.StartsWith("Create") &&
                            !t.Name.StartsWith("Update"))
                .ToArray();

            // Оставляем только те DTO, для которых есть соответствующая Entity (по имени)
            var readDtoTypes = candidateReadDtoTypes
                .Where(dto =>
                {
                    var entityName = dto.Name.Substring(0, dto.Name.Length - "DTO".Length); // "ProjectDTO" -> "Project"
                    return entityTypes.Any(e => e.Name == entityName);
                })
                .ToArray();

            var handlerGenericType = typeof(GetAllEntitiesQueryHandler<,>);
            var queryGenericType = typeof(GetAllEntitiesQuery<,>);
            var responseGenericType = typeof(GetAllEntitiesQueryResponse<,>);

            foreach (var readDtoType in readDtoTypes)
            {
                // Формируем типы с TId = Guid
                var queryType = queryGenericType.MakeGenericType(typeof(Guid), readDtoType);
                var responseType = responseGenericType.MakeGenericType(typeof(Guid), readDtoType);
                var resultResponseType = typeof(Result<>).MakeGenericType(responseType);
                var handlerType = handlerGenericType.MakeGenericType(typeof(Guid), readDtoType);

                var interfaceType = typeof(IRequestHandler<,>).MakeGenericType(queryType, resultResponseType);

                services.AddScoped(interfaceType, handlerType);
            }
        }

        public static void AddMediatRGetPagedHandlers(this IServiceCollection services)
        {
            var appAssembly = typeof(BaseDTO<>).Assembly;
            var domainAssembly = typeof(BaseEntity<>).Assembly;
            if (appAssembly == null || domainAssembly == null) return;

            // Находим все сущности
            var entityTypes = domainAssembly.GetTypes()
                .Where(t => !t.IsAbstract && !t.IsInterface &&
                            t.IsSubclassOfRawGeneric(typeof(BaseEntity<>)))
                .ToArray();

            // Находим candidate read DTO
            var candidateReadDtoTypes = appAssembly.GetTypes()
                .Where(t => !t.IsAbstract && !t.IsInterface &&
                            t.IsSubclassOfRawGeneric(typeof(BaseDTO<>)) &&
                            t.Name.EndsWith("DTO") &&
                            !t.Name.StartsWith("Create") &&
                            !t.Name.StartsWith("Update"))
                .ToArray();

            // Только DTO для которых есть соответствующая Entity
            var readDtoTypes = candidateReadDtoTypes
                .Where(dto =>
                {
                    var entityName = dto.Name.Substring(0, dto.Name.Length - "DTO".Length);
                    return entityTypes.Any(e => e.Name == entityName);
                })
                .ToArray();

            var handlerGenericType = typeof(GetPagedQueryHandler<,>);
            var queryGenericType = typeof(GetPagedQuery<,>);
            var responseGenericType = typeof(GetPagedQueryResponse<,>);

            foreach (var readDtoType in readDtoTypes)
            {
                // Query
                var queryType = queryGenericType.MakeGenericType(typeof(Guid), readDtoType);
                // Response
                var responseType = responseGenericType.MakeGenericType(typeof(Guid), readDtoType);
                var resultResponseType = typeof(Result<>).MakeGenericType(responseType);
                // Handler
                var handlerType = handlerGenericType.MakeGenericType(typeof(Guid), readDtoType);

                // IRequestHandler<GetPagedQuery<Guid,TReadDto>, Result<GetPagedQueryResponse<Guid,TReadDto>>>
                var interfaceType = typeof(IRequestHandler<,>).MakeGenericType(queryType, resultResponseType);

                services.AddScoped(interfaceType, handlerType);
            }
        }

        public static void AddMediatRGetByIdHandlers(this IServiceCollection services)
        {
            var appAssembly = typeof(BaseDTO<>).Assembly;
            var domainAssembly = typeof(BaseEntity<>).Assembly;
            if (appAssembly == null || domainAssembly == null) return;

            // Все сущности
            var entityTypes = domainAssembly.GetTypes()
                .Where(t => !t.IsAbstract && !t.IsInterface &&
                            t.IsSubclassOfRawGeneric(typeof(BaseEntity<>)))
                .ToArray();

            // Только "read" DTO: наследники BaseDTO<>, имя оканчивается на "DTO", не начинается с Create/Update
            var candidateReadDtoTypes = appAssembly.GetTypes()
                .Where(t => !t.IsAbstract && !t.IsInterface &&
                            t.IsSubclassOfRawGeneric(typeof(BaseDTO<>)) &&
                            t.Name.EndsWith("DTO") &&
                            !t.Name.StartsWith("Create") &&
                            !t.Name.StartsWith("Update"))
                .ToArray();

            // Фильтруем по существующим Entity
            var readDtoTypes = candidateReadDtoTypes
                .Where(dto =>
                {
                    var entityName = dto.Name.Substring(0, dto.Name.Length - "DTO".Length);
                    return entityTypes.Any(e => e.Name == entityName);
                })
                .ToArray();

            var handlerGenericType = typeof(GetByIdQueryHandler<,>);
            var queryGenericType = typeof(GetByIdQuery<,>);
            var responseGenericType = typeof(GetByIdQueryResponse<,>);

            foreach (var readDtoType in readDtoTypes)
            {
                // Query: GetByIdQuery<Guid, TReadDto>
                var queryType = queryGenericType.MakeGenericType(typeof(Guid), readDtoType);
                // Response: GetByIdQueryResponse<Guid, TReadDto>
                var responseType = responseGenericType.MakeGenericType(typeof(Guid), readDtoType);
                var resultResponseType = typeof(Result<>).MakeGenericType(responseType);
                // Handler: GetByIdQueryHandler<Guid, TReadDto>
                var handlerType = handlerGenericType.MakeGenericType(typeof(Guid), readDtoType);

                // IRequestHandler<GetByIdQuery<Guid,TReadDto>, Result<GetByIdQueryResponse<Guid,TReadDto>>>
                var interfaceType = typeof(IRequestHandler<,>).MakeGenericType(queryType, resultResponseType);

                services.AddScoped(interfaceType, handlerType);
            }
        }



        // ======================  UPDATE HANDLERS  ==========================

        public static void AddMediatRUpdateHandlers(this IServiceCollection services)
        {
            var assembly = Assembly.GetAssembly(typeof(ServiceCollectionExtensions));
            if (assembly == null) return;

            var pairs = GetDtoPairs(assembly, "CompanyName.SolutionName.Application.Common.Models", "Update");

            var handlerGenericType = typeof(UpdateEntityCommandHandler<,>); // теперь два generic
            var commandGenericType = typeof(UpdateEntityCommand<,>);       // два generic
            var responseType = typeof(Result<UpdateEntityCommandResponse>); // фиксированный тип ответа

            foreach (var pair in pairs)
            {
                // Генерация конкретного handler-а и command-а
                var concreteHandlerType = handlerGenericType.MakeGenericType(typeof(Guid), pair.T3);
                var concreteCommandType = commandGenericType.MakeGenericType(typeof(Guid), pair.T3);

                // Создание интерфейса IRequestHandler<Command, Response>
                var interfaceType = typeof(IRequestHandler<,>).MakeGenericType(concreteCommandType, responseType);

                services.AddScoped(interfaceType, concreteHandlerType);
            }
        }

        // ======================  DELETE HANDLERS  ==========================

        public static void AddMediatRDeleteHandlers(this IServiceCollection services)
        {
            var domainAssembly = typeof(BaseEntity<>).Assembly;

            // Находим все сущности
            var entityTypes = domainAssembly.GetTypes()
                .Where(t => !t.IsAbstract && !t.IsInterface &&
                            t.IsSubclassOfRawGeneric(typeof(BaseEntity<>)))
                .ToArray();

            var handlerGenericType = typeof(DeleteEntityCommandHandler<,>);
            var commandGenericType = typeof(DeleteEntityCommand<,>);
            var responseType = typeof(Result<DeleteEntityCommandResponse>);

            foreach (var entityType in entityTypes)
            {
                // Генерация конкретного handler-а и command-а
                var concreteHandlerType = handlerGenericType.MakeGenericType(typeof(Guid), entityType);
                var concreteCommandType = commandGenericType.MakeGenericType(typeof(Guid), entityType);

                // Создание интерфейса IRequestHandler<Command, Response>
                var interfaceType = typeof(IRequestHandler<,>).MakeGenericType(concreteCommandType, responseType);

                services.AddScoped(interfaceType, concreteHandlerType);
            }
        }



        // ======================  ПАРСИНГ DTO (общий)  ==========================

        private static (Type T2, Type T3)[] GetDtoPairs(Assembly assembly, string dtoNamespace, string prefix)
        {
            var dtoTypes = assembly.GetTypes()
                .Where(t => t.Namespace != null &&
                            t.Namespace.StartsWith(dtoNamespace) &&
                            !t.IsAbstract && !t.IsInterface)
                .ToArray();

            return dtoTypes
                .Select(dto =>
                {
                    var target = dtoTypes.FirstOrDefault(t => t.Name == prefix + dto.Name);
                    return target != null ? (dto, target) : default;
                })
                .Where(x => x != default)
                .Select(x => (x.dto, x.target))
                .ToArray();
        }

        // ======================  ОБЩАЯ РЕГИСТРАЦИЯ HANDLER'ОВ  ==========================

        private static void RegisterHandler(IServiceCollection services,
                                            Type handlerGenericType,
                                            Type commandGenericType,
                                            Type responseGenericType,
                                            Type T1,
                                            Type T2,
                                            Type T3)
        {
            var concreteHandlerType = handlerGenericType.MakeGenericType(T1, T2, T3);
            var commandType = commandGenericType.MakeGenericType(T1, T2, T3);
            var responseInnerType = typeof(CreateEntityCommandResponse<,>).MakeGenericType(T1, T2);
            var responseType = responseGenericType.MakeGenericType(responseInnerType);
            var interfaceType = typeof(IRequestHandler<,>).MakeGenericType(commandType, responseType);

            services.AddScoped(interfaceType, concreteHandlerType);
        }
    }
}
