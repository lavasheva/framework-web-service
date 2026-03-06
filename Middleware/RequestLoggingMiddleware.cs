
namespace Task1Framework.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public RequestLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        var requestId = Guid.NewGuid().ToString();
        context.Items["RequestId"] = requestId;

        Console.WriteLine($"[{requestId}] Request {context.Request.Method} {context.Request.Path}");

        await _next(context);

        Console.WriteLine($"[{requestId}] Response {context.Response.StatusCode}");
    }
}
