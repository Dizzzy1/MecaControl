using Aplicada1.Core;
using MecaControlRD.Application.Interfaces;
using MecaControlRD.Domain.Entities;
using System.Linq.Expressions;

namespace MecaControlRD.Application.Services;

public class PagoService(
    IPagoRepository repository
) : IServiceResult<Pago, int>
{
    public async Task<Result> Guardar(Pago pago)
    {
        var resultado = await repository.Guardar(pago);
        return Result.Success(resultado);
    }

    public async Task<Result<Pago?>> Buscar(int pagoId)
    {
        var pago = await repository.Buscar(pagoId);
        return pago;
    }

    public async Task<Result<List<Pago>>> GetList(
        Expression<Func<Pago, bool>> criterio)
    {
        var pagos = await repository.GetList(criterio);
        return pagos;
    }

    public async Task<Result> Eliminar(int pagoId)
    {
        var resultado = await repository.Eliminar(pagoId);
        return Result.Success(resultado);
    }
}