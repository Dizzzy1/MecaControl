using Aplicada1.Core;
using MecaControlRD.Application.Interfaces;
using MecaControlRD.Domain.Entities;
using System.Linq.Expressions;

namespace MecaControlRD.Application.Services;

public class TrabajoService(
    ITrabajoRepository repository
) : IServiceResult<Trabajo, int>
{
    public async Task<Result> Guardar(Trabajo trabajo)
    {
        var resultado = await repository.Guardar(trabajo);
        return Result.Success(resultado);
    }

    public async Task<Result<Trabajo?>> Buscar(int trabajoId)
    {
        var trabajo = await repository.Buscar(trabajoId);
        return trabajo;
    }

    public async Task<Result<List<Trabajo>>> GetList(
        Expression<Func<Trabajo, bool>> criterio)
    {
        var trabajos = await repository.GetList(criterio);
        return trabajos;
    }

    public async Task<Result> Eliminar(int trabajoId)
    {
        var resultado = await repository.Eliminar(trabajoId);
        return Result.Success(resultado);
    }
}