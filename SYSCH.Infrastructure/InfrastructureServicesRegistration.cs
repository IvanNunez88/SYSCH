using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SYSCH.Application.Contract.Persistences;
using SYSCH.Application.Data;
using SYSCH.Infrastructure.Context;
using SYSCH.Infrastructure.Repository;

namespace SYSCH.Infrastructure;

public static class InfrastructureServicesRegistration
{

    public static IServiceCollection AddServicesInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        services.AddScoped<ISqlDbConnection, SqlDbConnection>();
        services.AddScoped<ITurnoRepository, TurnoRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }

}
