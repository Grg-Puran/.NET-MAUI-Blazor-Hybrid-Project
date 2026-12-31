using Microsoft.Extensions.DependencyInjection;

namespace MauiBlazorUi.Services;

/// <summary>
/// Registers the app's services in one place. MauiProgram.cs calls
/// AddGradeBookServices() once; swapping a demo service for its SQLite
/// version later means changing one line here.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGradeBookServices(this IServiceCollection services)
    {
        services.AddSingleton<IAuthService, DemoAuthService>();
        services.AddSingleton<IStudentService, InMemoryStudentService>();
        return services;
    }
}
