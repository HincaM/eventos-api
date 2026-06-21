using Eventos.Application.Interfaces.Repositories;
using Eventos.Application.Interfaces.Services;
using Eventos.Infrastructure.Auth;
using Eventos.Infrastructure.BackgroundServices;
using Eventos.Infrastructure.Persistence.Context;
using Eventos.Infrastructure.Persistence.Repositories;
using Eventos.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Eventos.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var usePostgres = configuration.GetValue("UsePostgres", true);

        services.AddDbContext<EventosDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IEventoRepository, EventoRepository>();
        services.AddScoped<IReservaRepository, ReservaRepository>();
        services.AddScoped<IVenueRepository, VenueRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();

        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddSingleton<ICodigoReservaGenerator, CodigoReservaGenerator>();

        services.AddScoped<IEventoService, EventoService>();
        services.AddScoped<IReservaService, ReservaService>();
        services.AddScoped<IVenueService, VenueService>();

        services.Configure<JwtOptions>(options => configuration.GetSection("Jwt").Bind(options));
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddHostedService<EventoVencimientoBackgroundService>();

        return services;
    }
}
