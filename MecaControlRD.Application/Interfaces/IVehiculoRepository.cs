using MecaControlRD.Domain.Entities;
using System.Linq.Expressions;

namespace MecaControlRD.Application.Interfaces;

public interface IVehiculoRepository
{
    Task<bool> Guardar(Vehiculo vehiculo);

    Task<Vehiculo?> Buscar(int vehiculoId);

    Task<List<Vehiculo>> GetList(
        Expression<Func<Vehiculo, bool>> criterio);

    Task<bool> Eliminar(int vehiculoId);

    Task<bool> TieneTrabajosAsociados(int vehiculoId);
}