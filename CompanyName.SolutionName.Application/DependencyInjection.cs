using CompanyName.SolutionName.Application.Behaviors;
using CompanyName.SolutionName.Application.Core;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace CompanyName.SolutionName.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();

            // Регистрация MediatR
            services.AddMediatR(assembly);

            services.AddMediatRCreateHandlers();
            services.AddMediatRGetAllHandlers();
            services.AddMediatRUpdateHandlers();
            services.AddMediatRDeleteHandlers();
            services.AddMediatRGetPagedHandlers();
            services.AddMediatRGetByIdHandlers();

            // Регистрация ValidationBehavior
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            // Автоматическая регистрация всех валидаторов FluentValidation из текущей сборки
            services.AddValidatorsFromAssembly(assembly);

            // Добавление AutoMapper
            services.AddAutoMapper(cfg =>
            {
                cfg.AddMaps(assembly);
            });

            // Регистрация транзакций
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));

            // тут регистрация сервисов
            // create сервисы
            services.AddCreateServices();
            // read сервисы
            services.AddReadServices();
            // update сервисы
            services.AddUpdateServices();
            // delete сервисы
            services.AddDeleteServices();

            return services;
        }

        private static IServiceCollection AddMediatR(this IServiceCollection services, Assembly assembly) =>
           services.AddMediatR(cfg =>
           {
               cfg.RegisterServicesFromAssembly(assembly);
               cfg.RegisterGenericHandlers = true;
               cfg.MaxTypesClosing = 0;
           });

    }
}
