
using System.Diagnostics;

namespace Task1Framework.Middleware;

public class TimingMiddleware
{
    private readonly RequestDelegate _next;

    public TimingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        var sw = Stopwatch.StartNew();

        await _next(context);

        sw.Stop();

        var requestId = context.Items["RequestId"]?.ToString();
        Console.WriteLine($"[{requestId}] Execution time: {sw.ElapsedMilliseconds} ms");
    }
}
