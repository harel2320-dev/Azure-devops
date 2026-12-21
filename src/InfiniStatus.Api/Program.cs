using InfiniStatus.Core;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var version = Environment.GetEnvironmentVariable("APP_VERSION") ?? "0.0.0-dev";

app.MapGet("/health", () => Results.Ok(StatusService.Check("InfiniStatus", true)));
app.MapGet("/version", () => Results.Ok(new { version }));

await app.RunAsync();
