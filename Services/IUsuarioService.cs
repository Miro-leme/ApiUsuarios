using ApiUsuarios.DTOs;
using ApiUsuarios.Models;

namespace ApiUsuarios.Services;

public interface IUsuarioService
{
    Usuario Criar(CriarUsuarioDto dto);
    IReadOnlyCollection<Usuario> Listar();
    Usuario? ObterPorId(Guid id);
    Usuario? Atualizar(Guid id, AtualizarUsuarioDto dto);
    Usuario? Desativar(Guid id);
}
