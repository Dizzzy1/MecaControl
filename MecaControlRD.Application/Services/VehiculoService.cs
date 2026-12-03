using Aplicada1.Core;
using MecaControlRD.Application.Interfaces;
using MecaControlRD.Domain.Entities;
using System.Linq.Expressions;

namespace MecaControlRD.Application.Services;

public class VehiculoService(
    IVehiculoRepository repository
) : IServiceResult<Vehiculo, int>
{
    public async Task<Result> Guardar(Vehiculo vehiculo)
    {
        var resultado = await repository.Guardar(vehiculo);
        return Result.Success(resultado);
    }

    public async Task<Result<Vehiculo?>> Buscar(int vehiculoId)
    {
        var vehiculo = await repository.Buscar(vehiculoId);
        return vehiculo;
    }

    public async Task<Result<List<Vehiculo>>> GetList(
        Expression<Func<Vehiculo, bool>> criterio)
    {
        var vehiculos = await repository.GetList(criterio);
        return vehiculos;
    }

    public async Task<Result> Eliminar(int vehiculoId)
    {
        var resultado = await repository.Eliminar(vehiculoId);
        return Result.Success(resultado);
    }

    public async Task<bool> TieneTrabajosAsociados(int vehiculoId)
    {
        return await repository.TieneTrabajosAsociados(vehiculoId);
    }
}