using Eventos.Application.Interfaces.Repositories;
using Eventos.Application.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Eventos.Infrastructure.BackgroundServices;

public class EventoVencimientoBackgroundService(
    IServiceScopeFactory scopeFactory,
    ILogger<EventoVencimientoBackgroundService> logger) : BackgroundService
{
    private static readonly TimeSpan Intervalo = TimeSpan.FromHours(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Intervalo);

        do
        {
            await MarcarEventosVencidosAsync(stoppingToken);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task MarcarEventosVencidosAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var eventoRepository = scope.ServiceProvider.GetRequiredService<IEventoRepository>();
        var dateTimeProvider = scope.ServiceProvider.GetRequiredService<IDateTimeProvider>();

        try
        {
            var actualizados = await eventoRepository.MarcarVencidosComoCompletadosAsync(dateTimeProvider.Now, cancellationToken);
            if (actualizados > 0)
            {
                logger.LogInformation("Se marcaron {Cantidad} evento(s) como completados por vencimiento.", actualizados);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al validar el vencimiento de eventos.");
        }
    }
}
