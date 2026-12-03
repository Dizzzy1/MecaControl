using MecaControlRD.Application.Interfaces;
using MecaControlRD.Domain.Entities;
using MecaControlRD.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MecaControlRD.Infrastructure.Repositories;

public class RecordatorioRepository(
    IDbContextFactory<MecaControlDbContext> contextFactory
) : IRecordatorioRepository
{
    public async Task<bool> Guardar(Recordatorio recordatorio)
    {
        if (!await Existe(recordatorio.RecordatorioId))
            return await Insertar(recordatorio);

        return await Modificar(recordatorio);
    }

    private async Task<bool> Existe(int recordatorioId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Recordatorios
            .AnyAsync(r => r.RecordatorioId == recordatorioId);
    }

    private async Task<bool> Insertar(Recordatorio recordatorio)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        contexto.Recordatorios.Add(recordatorio);

        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Recordatorio recordatorio)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        contexto.Recordatorios.Update(recordatorio);

        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Recordatorio?> Buscar(int recordatorioId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Recordatorios
            .FirstOrDefaultAsync(r => r.RecordatorioId == recordatorioId);
    }

    public async Task<List<Recordatorio>> GetList(
        Expression<Func<Recordatorio, bool>> criterio)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Recordatorios
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> Eliminar(int recordatorioId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Recordatorios
            .Where(r => r.RecordatorioId == recordatorioId)
            .ExecuteDeleteAsync() > 0;
    }
}