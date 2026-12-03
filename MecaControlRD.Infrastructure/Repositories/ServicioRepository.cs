using MecaControlRD.Application.Interfaces;
using MecaControlRD.Domain.Entities;
using MecaControlRD.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MecaControlRD.Infrastructure.Repositories;

public class ServicioRepository(
    IDbContextFactory<MecaControlDbContext> contextFactory
) : IServicioRepository
{
    public async Task<bool> Guardar(Servicio servicio)
    {
        if (!await Existe(servicio.ServiciosId))
            return await Insertar(servicio);

        return await Modificar(servicio);
    }

    private async Task<bool> Existe(int serviciosId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Servicios
            .AnyAsync(s => s.ServiciosId == serviciosId);
    }

    private async Task<bool> Insertar(Servicio servicio)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        contexto.Servicios.Add(servicio);

        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Servicio servicio)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        contexto.Servicios.Update(servicio);

        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Servicio?> Buscar(int serviciosId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Servicios
            .FirstOrDefaultAsync(s => s.ServiciosId == serviciosId);
    }

    public async Task<List<Servicio>> GetList(
        Expression<Func<Servicio, bool>> criterio)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Servicios
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> Eliminar(int serviciosId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Servicios
            .Where(s => s.ServiciosId == serviciosId)
            .ExecuteDeleteAsync() > 0;
    }
}