namespace ApiUsuarios.Middlewares;

public sealed class RequestTimingMiddleware
{
    public static readonly object StopwatchKey = new();

    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;

    public RequestTimingMiddleware(
        RequestDelegate next,
        ILogger<RequestTimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        context.Items[StopwatchKey] = stopwatch;

        await _next(context);

        stopwatch.Stop();

        _logger.LogInformation(
            "Requisição {Metodo} {Caminho} finalizada com status {StatusCode} em {Tempo} ms",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            stopwatch.Elapsed.TotalMilliseconds);
    }
}