using library.Data;
using library.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddOpenApi();
builder.Services.AddScoped<IClock, SystemClock>();
builder.Services.AddScoped<IGreetingService, ArabicGreeting>();

builder.Services.AddScoped<IScopedOp, OperationIdService>();
builder.Services.AddSingleton<ISingletonOp, OperationIdService>();
builder.Services.AddTransient<ITransientOp, OperationIdService>();
var app = builder.Build();

app.MapGet("/time", (IClock clock) => clock.UtcNow);
app.MapGet("/greet/{name}", (string name, IGreetingService greeting) => greeting.Greet(name));
app.MapGet(
    "/lifetime",
    (
        ISingletonOp s1,
        ISingletonOp s2,
        IScopedOp sc1,
        IScopedOp sc2,
        ITransientOp t1,
        ITransientOp t2
    ) =>
    {
        return new
        {
            singleton1 = s1.OperationId,
            singleton2 = s2.OperationId,
            scoped1 = sc1.OperationId,
            scoped2 = sc2.OperationId,
            transient1 = t1.OperationId,
            transient2 = t2.OperationId,
        };
    }
);

app.Run();
