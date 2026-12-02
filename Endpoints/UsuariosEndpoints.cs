using ApiUsuarios.DTOs;
using ApiUsuarios.Filters;
using ApiUsuarios.Models;
using ApiUsuarios.Services;

namespace ApiUsuarios.Endpoints;

public static class UsuariosEndpoints
{
    public static IEndpointRouteBuilder MapUsuariosEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/usuarios")
            .WithTags("Usuários");

        group.MapPost("/", (CriarUsuarioDto dto, IUsuarioService service, HttpContext context) =>
        {
            var usuario = service.Criar(dto);
            var resposta = ParaResposta(usuario);
            return Results.Created($"/api/v1/usuarios/{usuario.Id}",
                Envelope(context, resposta));
        })
        .AddEndpointFilter<ValidationFilter>()
        .WithSummary("Cadastra um usuário");

        group.MapGet("/", (IUsuarioService service, HttpContext context) =>
        {
            var usuarios = service.Listar().Select(ParaResposta).ToArray();
            return Results.Ok(Envelope(context, usuarios));
        }).WithSummary("Lista todos os usuários, inclusive inativos");

        group.MapGet("/{id:guid}", (Guid id, IUsuarioService service, HttpContext context) =>
        {
            var usuario = service.ObterPorId(id);
            return usuario is null
                ? Erro(context, 404, "usuario_nao_encontrado", "Usuário não encontrado.")
                : Results.Ok(Envelope(context, ParaResposta(usuario)));
        }).WithSummary("Consulta um usuário pelo ID");

        group.MapPut("/{id:guid}", (Guid id, AtualizarUsuarioDto dto,
            IUsuarioService service, HttpContext context) =>
        {
            var usuario = service.Atualizar(id, dto);
            return usuario is null
                ? Erro(context, 404, "usuario_nao_encontrado", "Usuário não encontrado.")
                : Results.Ok(Envelope(context, ParaResposta(usuario)));
        })
        .AddEndpointFilter<ValidationFilter>()
        .WithSummary("Atualiza nome, e-mail e cargo");

        group.MapPatch("/{id:guid}/desativacao", (Guid id,
            IUsuarioService service, HttpContext context) =>
        {
            var usuario = service.Desativar(id);
            return usuario is null
                ? Erro(context, 404, "usuario_nao_encontrado", "Usuário não encontrado.")
                : Results.Ok(Envelope(context, ParaResposta(usuario)));
        }).WithSummary("Desativa um usuário sem removê-lo");

        return app;
    }

    private static UsuarioRespostaDto ParaResposta(Usuario u) =>
        new(
            u.Id,
            u.Nome,
            u.Email,
            u.Ativo,
            u.CriadoEm.ToUniversalTime().ToString("dd/MM/yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture),
            u.AtualizadoEm?.ToUniversalTime().ToString("dd/MM/yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture),
            u.Cargo);

    private static ApiEnvelope<T> Envelope<T>(HttpContext context, T data)
    {
        var elapsed = context.Items.TryGetValue(Middlewares.RequestTimingMiddleware.StopwatchKey, out var value)
            && value is System.Diagnostics.Stopwatch sw ? sw.Elapsed.TotalMilliseconds : 0;

        return new ApiEnvelope<T>(
            data,
            DateTime.UtcNow.ToString("dd/MM/yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture),
            $"{elapsed:F0} ms");
    }

    private static IResult Erro(HttpContext context, int status, string codigo, string mensagem) =>
        Results.Json(Envelope(context, new ErroResposta(codigo, mensagem)), statusCode: status);
}
