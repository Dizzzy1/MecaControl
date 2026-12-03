using MecaControlRD.Domain.Entities;
using System.Linq.Expressions;

namespace MecaControlRD.Application.Interfaces;

public interface ITrabajoRepository
{
    Task<bool> Guardar(Trabajo trabajo);

    Task<Trabajo?> Buscar(int trabajoId);

    Task<List<Trabajo>> GetList(
        Expression<Func<Trabajo, bool>> criterio);

    Task<bool> Eliminar(int trabajoId);
}