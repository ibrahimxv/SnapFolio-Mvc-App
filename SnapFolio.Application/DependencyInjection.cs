using Microsoft.Extensions.DependencyInjection;
using SnapFolio.Application.Interfaces;
using SnapFolio.Application.Services;

namespace SnapFolio.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IHomeService, HomeService>();
        services.AddScoped<IContactService, ContactService>();
        return services;
    }
}

