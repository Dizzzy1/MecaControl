using Aplicada1.Core;
using MecaControlRD.Application.Interfaces;
using MecaControlRD.Domain.Entities;
using System.Linq.Expressions;

namespace MecaControlRD.Application.Services;

public class UsuarioService(
    IUsuarioRepository repository
) : IServiceResult<Usuario, int>
{
    public async Task<Result> Guardar(Usuario usuario)
    {
        var resultado = await repository.Guardar(usuario);
        return Result.Success(resultado);
    }

    public async Task<Result<Usuario?>> Buscar(int usuarioId)
    {
        var usuario = await repository.Buscar(usuarioId);
        return usuario;
    }

    public async Task<Result<List<Usuario>>> GetList(
        Expression<Func<Usuario, bool>> criterio)
    {
        var usuarios = await repository.GetList(criterio);
        return usuarios;
    }

    public async Task<Result> Eliminar(int usuarioId)
    {
        var resultado = await repository.Eliminar(usuarioId);
        return Result.Success(resultado);
    }
}