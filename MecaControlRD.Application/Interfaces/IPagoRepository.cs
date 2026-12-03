using MecaControlRD.Domain.Entities;
using System.Linq.Expressions;

namespace MecaControlRD.Application.Interfaces;

public interface IPagoRepository
{
    Task<bool> Guardar(Pago pago);

    Task<Pago?> Buscar(int pagoId);

    Task<List<Pago>> GetList(
        Expression<Func<Pago, bool>> criterio);

    Task<bool> Eliminar(int pagoId);
}