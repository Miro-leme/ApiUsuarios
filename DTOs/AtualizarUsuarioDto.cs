using System.ComponentModel.DataAnnotations;

namespace ApiUsuarios.DTOs;

public sealed class AtualizarUsuarioDto
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 120 caracteres.")]
    public string Nome { get; init; } = string.Empty;

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(254)]
    public string Email { get; init; } = string.Empty;

    [StringLength(100)]
    public string? Cargo { get; init; }
}
