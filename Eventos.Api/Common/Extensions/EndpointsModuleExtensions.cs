using Eventos.Api.Common.Interfaces;
using System.Reflection;

namespace Eventos.Api.Common.Extensions;

public static class EndpointsModuleExtensions
{
    public static void MapEndpointsModules(this IEndpointRouteBuilder app, Assembly assembly)
    {
        var moduleType = typeof(IEndpointsModule);

        var modules = assembly.GetTypes()
            .Where(type => moduleType.IsAssignableFrom(type) && type is { IsAbstract: false, IsInterface: false })
            .Select(type => (IEndpointsModule)Activator.CreateInstance(type)!);

        foreach (var module in modules)
        {
            module.Register(app);
        }
    }
}
