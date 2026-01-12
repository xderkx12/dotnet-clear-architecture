using CompanyName.SolutionName.Application.Common.Interfaces.Services;
using CompanyName.SolutionName.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CompanyName.SolutionName.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // регистрация db контекста
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(
                    configuration.GetConnectionString("DefaultConnection")));

            // регистрация сервисов
            services.AddScoped<ITransactionService, TransactionService>();

            // тут регистрация репозиториев

            return services;
        }
    }
}
