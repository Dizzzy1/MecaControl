using MecaControlRD.Application.Interfaces;
using MecaControlRD.Domain.Entities;
using MecaControlRD.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MecaControlRD.Infrastructure.Repositories;

public class TrabajoRepository(
    IDbContextFactory<MecaControlDbContext> contextFactory
) : ITrabajoRepository
{
    public async Task<bool> Guardar(Trabajo trabajo)
    {
        if (!await Existe(trabajo.TrabajoId))
            return await Insertar(trabajo);

        return await Modificar(trabajo);
    }

    private async Task<bool> Existe(int trabajoId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Trabajos
            .AnyAsync(t => t.TrabajoId == trabajoId);
    }

    private async Task<bool> Insertar(Trabajo trabajo)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        contexto.Trabajos.Add(trabajo);

        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Trabajo trabajo)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        contexto.Trabajos.Update(trabajo);

        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Trabajo?> Buscar(int trabajoId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Trabajos
            .Include(t => t.Vehiculo)
            .Include(t => t.Servicios)
            .FirstOrDefaultAsync(t => t.TrabajoId == trabajoId);
    }

    public async Task<List<Trabajo>> GetList(
        Expression<Func<Trabajo, bool>> criterio)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Trabajos
            .Include(t => t.Vehiculo)
            .Include(t => t.Servicios)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> Eliminar(int trabajoId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Trabajos
            .Where(t => t.TrabajoId == trabajoId)
            .ExecuteDeleteAsync() > 0;
    }
}