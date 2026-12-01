using MiddlewareDemo.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();

app.Use(async (context, next) =>
{
    Console.WriteLine("Middleware 1 - Before");
    Console.WriteLine(context.Request.Method);
    Console.WriteLine(context.Request.Path);
    await next();
    Console.WriteLine("Middleware 1 - After");
});

app.Use(async (context, next) =>
{
    Console.WriteLine("Middleware 2 - Before");
    await next();
    Console.WriteLine("Middleware 2 - After");
});

app.MapGet("/", () =>
{
    Console.WriteLine("Endpoint executed");
    return "Welcome to Transflower";
});

app.MapGet("/products", () =>
{
    return new[]
    {
        new { Id = 1, Name = "Laptop" },
        new { Id = 2, Name = "Keyboard" }
    };
});

app.Run();
