using Aplicada1.Core;
using MecaControlRD.Application.Interfaces;
using MecaControlRD.Domain.Entities;
using System.Linq.Expressions;

namespace MecaControlRD.Application.Services;

public class ClienteService(
    IClienteRepository repository
) : IServiceResult<Cliente, int>
{
    public async Task<Result> Guardar(Cliente cliente)
    {
        var resultado = await repository.Guardar(cliente);
        return Result.Success(resultado);
    }

    public async Task<Result<Cliente?>> Buscar(int clienteId)
    {
        var cliente = await repository.Buscar(clienteId);
        return cliente;
    }

    public async Task<Result<List<Cliente>>> GetList(
        Expression<Func<Cliente, bool>> criterio)
    {
        var clientes = await repository.GetList(criterio);
        return clientes;
    }

    public async Task<Result> Eliminar(int clienteId)
    {
        var eliminado = await repository.Eliminar(clienteId);
        return Result.Success(eliminado);
    }
}