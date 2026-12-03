using MecaControlRD.Application.Interfaces;
using MecaControlRD.Domain.Entities;
using MecaControlRD.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MecaControlRD.Infrastructure.Repositories;

public class ClienteRepository(
    IDbContextFactory<MecaControlDbContext> contextFactory
) : IClienteRepository
{
    public async Task<bool> Guardar(Cliente cliente)
    {
        if (!await Existe(cliente.ClienteId))
        {
            return await Insertar(cliente);
        }

        return await Modificar(cliente);
    }

    private async Task<bool> Existe(int clienteId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Clientes
            .AnyAsync(c => c.ClienteId == clienteId);
    }

    private async Task<bool> Insertar(Cliente cliente)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        contexto.Clientes.Add(cliente);

        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Cliente cliente)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        contexto.Clientes.Update(cliente);

        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Cliente?> Buscar(int clienteId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Clientes
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId);
    }

    public async Task<List<Cliente>> GetList(
        Expression<Func<Cliente, bool>> criterio)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Clientes
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> Eliminar(int clienteId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Clientes
            .Where(c => c.ClienteId == clienteId)
            .ExecuteDeleteAsync() > 0;
    }
}