using Aplicada1.Core;
using MecaControlRD.Application.Interfaces;
using MecaControlRD.Domain.Entities;
using System.Linq.Expressions;

namespace MecaControlRD.Application.Services;

public class ServicioService(
    IServicioRepository repository
) : IServiceResult<Servicio, int>
{
    public async Task<Result> Guardar(Servicio servicio)
    {
        var resultado = await repository.Guardar(servicio);
        return Result.Success(resultado);
    }

    public async Task<Result<Servicio?>> Buscar(int serviciosId)
    {
        var servicio = await repository.Buscar(serviciosId);
        return servicio;
    }

    public async Task<Result<List<Servicio>>> GetList(
        Expression<Func<Servicio, bool>> criterio)
    {
        var servicios = await repository.GetList(criterio);
        return servicios;
    }

    public async Task<Result> Eliminar(int serviciosId)
    {
        var resultado = await repository.Eliminar(serviciosId);
        return Result.Success(resultado);
    }
}