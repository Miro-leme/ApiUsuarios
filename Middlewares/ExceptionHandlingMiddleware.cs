using ApiUsuarios.DTOs;
using ApiUsuarios.Filters;
using ApiUsuarios.Services;
using System.Text.Json;

namespace ApiUsuarios.Middlewares;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (EmailDuplicadoException ex)
        {
            _logger.LogWarning("Conflito ao cadastrar/atualizar usuário: {Motivo}", ex.Message);
            await WriteError(context, StatusCodes.Status409Conflict, "email_duplicado",
                "O e-mail informado já está cadastrado.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado ao processar {Metodo} {Caminho}",
                context.Request.Method, context.Request.Path);
            await WriteError(context, StatusCodes.Status500InternalServerError,
                "erro_interno", "Ocorreu um erro interno. Tente novamente mais tarde.");
        }
    }

    private static async Task WriteError(HttpContext context, int status, string code, string message)
    {
        if (context.Response.HasStarted) throw new InvalidOperationException("A resposta já foi iniciada.");
        context.Response.Clear();
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json; charset=utf-8";

        var elapsed = context.Items.TryGetValue(RequestTimingMiddleware.StopwatchKey, out var value)
            && value is System.Diagnostics.Stopwatch sw ? sw.Elapsed.TotalMilliseconds : 0;

        var envelope = new ApiEnvelope<ErroResposta>(
            new ErroResposta(code, message),
            DateTime.UtcNow.ToString("dd/MM/yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture),
            $"{elapsed:F0} ms");

        await context.Response.WriteAsync(JsonSerializer.Serialize(envelope, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        }));
    }
}
