namespace library;

using library.Services;
using library.Settings;

public static class DependencyInjection
{
    public static IServiceCollection AddLibraryServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.Configure<LibrarySettings>(configuration.GetSection("LibrarySettings"));
        services.AddScoped<IClock, SystemClock>();
        services.AddScoped<IGreetingService, ArabicGreeting>();

        services.AddScoped<IScopedOp, OperationIdService>();
        services.AddSingleton<ISingletonOp, OperationIdService>();
        services.AddTransient<ITransientOp, OperationIdService>();
        services.AddScoped<IDueDateCalculator, DueDateCalculator>();
        return services;
    }
}
