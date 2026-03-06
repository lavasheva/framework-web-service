
using System.Text.Json;

namespace Task1Framework.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch(Exception ex)
        {
            context.Response.StatusCode = 400;
            context.Response.ContentType = "application/json";

            var requestId = context.Items["RequestId"]?.ToString();

            var error = new
            {
                code = "ERROR",
                message = ex.Message,
                requestId = requestId
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(error));
        }
    }
}
