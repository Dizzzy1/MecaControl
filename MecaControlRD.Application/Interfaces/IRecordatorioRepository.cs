using MecaControlRD.Domain.Entities;
using System.Linq.Expressions;

namespace MecaControlRD.Application.Interfaces;

public interface IRecordatorioRepository
{
    Task<bool> Guardar(Recordatorio recordatorio);

    Task<Recordatorio?> Buscar(int recordatorioId);

    Task<List<Recordatorio>> GetList(
        Expression<Func<Recordatorio, bool>> criterio);

    Task<bool> Eliminar(int recordatorioId);
}