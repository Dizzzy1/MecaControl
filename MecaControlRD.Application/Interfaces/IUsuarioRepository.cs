using MecaControlRD.Domain.Entities;
using System.Linq.Expressions;

namespace MecaControlRD.Application.Interfaces;

public interface IUsuarioRepository
{
    Task<bool> Guardar(Usuario usuario);

    Task<Usuario?> Buscar(int usuarioId);

    Task<List<Usuario>> GetList(
        Expression<Func<Usuario, bool>> criterio);

    Task<bool> Eliminar(int usuarioId);
}