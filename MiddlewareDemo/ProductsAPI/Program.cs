
using ProductsAPI.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Register controller services
builder.Services.AddControllers();

var app = builder.Build();

// Request Logging Middleware
app.UseMiddleware<RequestLoggingMiddleware>();

// Exception Handling Middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Map controller endpoints
app.MapControllers();

// Start application
app.Run();
