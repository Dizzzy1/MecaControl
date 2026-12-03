using MecaControlRD.Domain.Entities;
using System.Linq.Expressions;

namespace MecaControlRD.Application.Interfaces;

public interface IServicioRepository
{
    Task<bool> Guardar(Servicio servicio);

    Task<Servicio?> Buscar(int serviciosId);

    Task<List<Servicio>> GetList(
        Expression<Func<Servicio, bool>> criterio);

    Task<bool> Eliminar(int serviciosId);
}