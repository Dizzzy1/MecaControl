using MecaControlRD.Application.Interfaces;
using MecaControlRD.Domain.Entities;
using MecaControlRD.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MecaControlRD.Infrastructure.Repositories;

public class VehiculoRepository(
    IDbContextFactory<MecaControlDbContext> contextFactory
) : IVehiculoRepository
{
    public async Task<bool> Guardar(Vehiculo vehiculo)
    {
        if (!await Existe(vehiculo.VehiculoId))
            return await Insertar(vehiculo);

        return await Modificar(vehiculo);
    }

    private async Task<bool> Existe(int vehiculoId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Vehiculos
            .AnyAsync(v => v.VehiculoId == vehiculoId);
    }

    private async Task<bool> Insertar(Vehiculo vehiculo)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        contexto.Vehiculos.Add(vehiculo);

        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Vehiculo vehiculo)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        contexto.Vehiculos.Update(vehiculo);

        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Vehiculo?> Buscar(int vehiculoId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Vehiculos
            .FirstOrDefaultAsync(v => v.VehiculoId == vehiculoId);
    }

    public async Task<List<Vehiculo>> GetList(
        Expression<Func<Vehiculo, bool>> criterio)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Vehiculos
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> Eliminar(int vehiculoId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Vehiculos
            .Where(v => v.VehiculoId == vehiculoId)
            .ExecuteDeleteAsync() > 0;
    }

    public async Task<bool> TieneTrabajosAsociados(int vehiculoId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Trabajos
            .AnyAsync(t => t.VehiculoId == vehiculoId);
    }
}