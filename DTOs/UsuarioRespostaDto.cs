namespace ApiUsuarios.DTOs;

public sealed record UsuarioRespostaDto(
    Guid Id,
    string Nome,
    string Email,
    bool Ativo,
    string CriadoEm,
    string? AtualizadoEm,
    string? Cargo);
