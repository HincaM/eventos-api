using Eventos.Application.Interfaces.Services;

namespace Eventos.Tests.Common;

public class FakeDateTimeProvider(DateTime now) : IDateTimeProvider
{
    public DateTime Now { get; } = now;
}
