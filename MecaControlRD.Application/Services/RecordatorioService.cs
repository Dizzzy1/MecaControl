using Aplicada1.Core;
using MecaControlRD.Application.Interfaces;
using MecaControlRD.Domain.Entities;
using System.Linq.Expressions;

namespace MecaControlRD.Application.Services;

public class RecordatorioService(
    IRecordatorioRepository repository
) : IServiceResult<Recordatorio, int>
{
    public async Task<Result> Guardar(Recordatorio recordatorio)
    {
        var resultado = await repository.Guardar(recordatorio);
        return Result.Success(resultado);
    }

    public async Task<Result<Recordatorio?>> Buscar(int recordatorioId)
    {
        var recordatorio = await repository.Buscar(recordatorioId);
        return recordatorio;
    }

    public async Task<Result<List<Recordatorio>>> GetList(
        Expression<Func<Recordatorio, bool>> criterio)
    {
        var recordatorios = await repository.GetList(criterio);
        return recordatorios;
    }

    public async Task<Result> Eliminar(int recordatorioId)
    {
        var resultado = await repository.Eliminar(recordatorioId);
        return Result.Success(resultado);
    }
}