var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
if (!int.TryParse(port, out var listenPort) || listenPort is < 1 or > 65535)
{
    throw new InvalidOperationException("PORT must be a TCP port between 1 and 65535.");
}
builder.WebHost.UseUrls($"http://0.0.0.0:{listenPort}");

var app = builder.Build();
app.MapGet("/", () => Results.Ok(new { service = "GreetingApi" }));
app.MapGet("/ready", () => Results.Ok(new { status = "ready", runtime = "aspnetcore-10" }));
app.MapGet("/greet/{name}", (string name) => Results.Ok(new { message = $"Hello, {name}!" }));
app.Run();
