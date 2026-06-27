using LifetimePressureDemo.Repositories;
using LifetimePressureDemo.Services;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<OrderRepository>();
builder.Services.AddSingleton<FraudClient>();
builder.Services.AddScoped<OrderService>();

var app = builder.Build();

app.MapGet("/", () => "Lifetime Pressure Demo");

app.MapGet("/baseline/{id:int}", async (
    int id,
    OrderService service,
    CancellationToken ct) =>
{
    var result = await service.CheckOrderBaselineAsync(id, ct);
    return Results.Ok(result);
});

app.MapGet("/retained/{id:int}", async (
    int id,
    OrderService service,
    CancellationToken ct) =>
{
    var result = await service.CheckOrderRetainedAsync(id, ct);
    return Results.Ok(result);
});

app.MapGet("/gcinfo", () =>
{
    var info = GC.GetConfigurationVariables();
    return Results.Ok(info);
});

app.MapGet("/memory", () =>
{
    var process = Process.GetCurrentProcess();
    var info = GC.GetGCMemoryInfo();

    static string ToMiB(long bytes) => $"{Math.Round(bytes / 1024d / 1024d, 2)} MiB";

    return Results.Ok(new
    {
        ManagedMemory = ToMiB(GC.GetTotalMemory(forceFullCollection: false)),
        HeapSize = ToMiB(info.HeapSizeBytes),
        Fragmented = ToMiB(info.FragmentedBytes),
        TotalCommitted = ToMiB(info.TotalCommittedBytes),
        MemoryLoad = ToMiB(info.MemoryLoadBytes),
        HighMemoryLoadThreshold = ToMiB(info.HighMemoryLoadThresholdBytes),
        WorkingSet = ToMiB(process.WorkingSet64),
        PrivateMemory = ToMiB(process.PrivateMemorySize64),
        Gen0 = GC.CollectionCount(0),
        Gen1 = GC.CollectionCount(1),
        Gen2 = GC.CollectionCount(2)
    });
});

app.Run();


