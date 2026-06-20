using System.Reflection;
using Eventos.Application.Common.Behaviors;
using Eventos.Domain.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Eventos.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        services.AddTransient(typeof(MediatR.IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        services.AddSingleton<EventoSolapamientoService>();

        return services;
    }
}
