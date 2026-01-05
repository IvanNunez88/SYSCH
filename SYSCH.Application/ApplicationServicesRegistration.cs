using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace SYSCH.Application;

public static class ApplicationServicesRegistration
{

    public static IServiceCollection AddServicesApplication(this IServiceCollection services)
    {
        //CONFIGURACION DE MEDIADOR

        services.AddMediatR(typeof(ApplicationServicesRegistration).Assembly);

        return services;

    }
}
