using Microsoft.AspNetCore.Http;
using System.Net;
using System.Text.Json;

public class ErrorHandlerMiddleware
{
    private readonly RequestDelegate _next;

    public ErrorHandlerMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);

            // Xử lý lỗi 404
            if (context.Response.StatusCode == (int)HttpStatusCode.NotFound && !context.Response.HasStarted)
            {
                context.Response.ContentType = "application/json";
                var problem = new
                {
                    type = "https://httpstatuses.com/404",
                    title = "Not Found",
                    status = 404,
                    detail = $"The requested resource [{context.Request.Path}] was not found.",
                    timestamp = DateTime.UtcNow
                };
                await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
            }
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var code = HttpStatusCode.InternalServerError;

        var result = JsonSerializer.Serialize(new
        {
            type = "https://httpstatuses.com/500",
            title = "Internal Server Error",
            status = (int)code,
            detail = ex.Message,
            timestamp = DateTime.UtcNow
        });

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;
        return context.Response.WriteAsync(result);
    }
}
