using MecaControlRD.Domain.Entities;
using System.Linq.Expressions;

namespace MecaControlRD.Application.Interfaces;

public interface IClienteRepository
{
    Task<bool> Guardar(Cliente cliente);

    Task<Cliente?> Buscar(int clienteId);

    Task<List<Cliente>> GetList(
        Expression<Func<Cliente, bool>> criterio);

    Task<bool> Eliminar(int clienteId);
}