using System.ComponentModel.DataAnnotations;
using ApiUsuarios.DTOs;
using ApiUsuarios.Middlewares;

namespace ApiUsuarios.Filters;

public sealed class ValidationFilter : IEndpointFilter
{
    private readonly ILogger<ValidationFilter> _logger;

    public ValidationFilter(ILogger<ValidationFilter> logger) => _logger = logger;

    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        foreach (var argument in context.Arguments)
        {
            if (argument is null) continue;

            var validationContext = new ValidationContext(argument);
            var validationResults = new List<ValidationResult>();
            if (!Validator.TryValidateObject(argument, validationContext, validationResults, validateAllProperties: true))
            {
                var errors = validationResults
                    .SelectMany(r => r.MemberNames.DefaultIfEmpty("entrada")
                        .Select(member => new { Campo = member, Mensagem = r.ErrorMessage ?? "Valor inválido." }))
                    .ToArray();

                _logger.LogWarning("Endpoint rejeitou uma entrada com {QuantidadeErros} erro(s) de validação",
                    errors.Length);

                return ApiResults.Erro(context.HttpContext, StatusCodes.Status400BadRequest,
                    "entrada_invalida", "Os dados enviados são inválidos.", errors);
            }
        }

        return await next(context);
    }
}

internal static class ApiResults
{
    public static IResult Erro(
        HttpContext httpContext,
        int status,
        string codigo,
        string mensagem,
        object? detalhes = null)
    {
        object payload;

        if (detalhes is null)
        {
            payload = new ApiUsuarios.DTOs.ErroResposta(codigo, mensagem);
        }
        else
        {
            payload = new
            {
                Codigo = codigo,
                Mensagem = mensagem,
                Detalhes = detalhes
            };
        }

        return Results.Json(
            ApiEnvelopeFactory.Criar(httpContext, payload),
            statusCode: status);
    }
}

internal static class ApiEnvelopeFactory
{
    public static ApiUsuarios.DTOs.ApiEnvelope<T> Criar<T>(HttpContext context, T dados)
    {
        var elapsed = context.Items.TryGetValue(RequestTimingMiddleware.StopwatchKey, out var value)
            && value is System.Diagnostics.Stopwatch sw ? sw.Elapsed.TotalMilliseconds : 0;

        return new ApiUsuarios.DTOs.ApiEnvelope<T>(
            dados,
            DateTime.UtcNow.ToString("dd/MM/yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture),
            $"{elapsed:F0} ms");
    }
}
