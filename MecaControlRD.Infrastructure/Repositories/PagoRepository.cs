using MecaControlRD.Application.Interfaces;
using MecaControlRD.Domain.Entities;
using MecaControlRD.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MecaControlRD.Infrastructure.Repositories;

public class PagoRepository(
    IDbContextFactory<MecaControlDbContext> contextFactory
) : IPagoRepository
{
    public async Task<bool> Guardar(Pago pago)
    {
        if (!await Existe(pago.PagoId))
            return await Insertar(pago);

        return await Modificar(pago);
    }

    private async Task<bool> Existe(int pagoId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Pagos
            .AnyAsync(p => p.PagoId == pagoId);
    }

    private async Task<bool> Insertar(Pago pago)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        contexto.Pagos.Add(pago);

        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Pago pago)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        contexto.Pagos.Update(pago);

        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Pago?> Buscar(int pagoId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Pagos
            .FirstOrDefaultAsync(p => p.PagoId == pagoId);
    }

    public async Task<List<Pago>> GetList(
        Expression<Func<Pago, bool>> criterio)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Pagos
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> Eliminar(int pagoId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Pagos
            .Where(p => p.PagoId == pagoId)
            .ExecuteDeleteAsync() > 0;
    }
}