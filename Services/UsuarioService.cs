using ApiUsuarios.DTOs;
using ApiUsuarios.Models;
using Microsoft.AspNetCore.Identity;
using System.Collections.Concurrent;

namespace ApiUsuarios.Services;

public sealed class UsuarioService : IUsuarioService
{
    private readonly ConcurrentDictionary<Guid, Usuario> _usuarios = new();
    private readonly IPasswordHasher<Usuario> _passwordHasher;
    private readonly object _emailLock = new();

    public UsuarioService(IPasswordHasher<Usuario> passwordHasher)
    {
        _passwordHasher = passwordHasher;
    }

    public Usuario Criar(CriarUsuarioDto dto)
    {
        lock (_emailLock)
        {
            if (EmailEmUso(dto.Email))
                throw new EmailDuplicadoException();

            var usuario = new Usuario
            {
                Id = Guid.NewGuid(),
                Nome = dto.Nome.Trim(),
                Email = NormalizarEmail(dto.Email),
                Ativo = true,
                CriadoEm = DateTime.UtcNow,
                Cargo = NormalizarCargo(dto.Cargo)
            };

            usuario.SenhaHash = _passwordHasher.HashPassword(usuario, dto.Senha);
            _usuarios[usuario.Id] = usuario;
            return usuario;
        }
    }

    public IReadOnlyCollection<Usuario> Listar() =>
        _usuarios.Values.OrderBy(u => u.Nome).ToArray();

    public Usuario? ObterPorId(Guid id) =>
        _usuarios.TryGetValue(id, out var usuario) ? usuario : null;

    public Usuario? Atualizar(Guid id, AtualizarUsuarioDto dto)
    {
        lock (_emailLock)
        {
            if (!_usuarios.TryGetValue(id, out var usuario))
                return null;

            var emailNormalizado = NormalizarEmail(dto.Email);
            if (_usuarios.Values.Any(u => u.Id != id &&
                string.Equals(u.Email, emailNormalizado, StringComparison.OrdinalIgnoreCase)))
                throw new EmailDuplicadoException();

            usuario.Nome = dto.Nome.Trim();
            usuario.Email = emailNormalizado;
            usuario.Cargo = NormalizarCargo(dto.Cargo);
            usuario.AtualizadoEm = DateTime.UtcNow;
            return usuario;
        }
    }

    public Usuario? Desativar(Guid id)
    {
        if (!_usuarios.TryGetValue(id, out var usuario))
            return null;

        // A operação é idempotente: desativar novamente mantém Ativo = false.
        lock (usuario)
        {
            usuario.Ativo = false;
            usuario.AtualizadoEm = DateTime.UtcNow;
        }
        return usuario;
    }

    private bool EmailEmUso(string email) =>
        _usuarios.Values.Any(u => string.Equals(
            u.Email, email.Trim(), StringComparison.OrdinalIgnoreCase));

    private static string NormalizarEmail(string email) => email.Trim().ToLowerInvariant();
    private static string? NormalizarCargo(string? cargo) =>
        string.IsNullOrWhiteSpace(cargo) ? null : cargo.Trim();
}

public sealed class EmailDuplicadoException : Exception
{
    public EmailDuplicadoException() : base("O e-mail informado já está cadastrado.") { }
}
