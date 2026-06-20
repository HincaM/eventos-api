using Eventos.Application.Interfaces.Services;

namespace Eventos.Infrastructure.Services;

public class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime Now => DateTime.Now;
}
