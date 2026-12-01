
using Microsoft.AspNetCore.Http.Extensions;

namespace ProductsAPI.Middlewares;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public RequestLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Log request details
        Console.WriteLine(
            $"Request: {context.Request.Method} {context.Request.GetDisplayUrl()}"
        );

        // Pass request to the next middleware
        await _next(context);

        // Log response status code
        Console.WriteLine(
            $"Response Status: {context.Response.StatusCode}"
        );
    }
}
