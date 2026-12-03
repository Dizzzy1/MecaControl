using MecaControlRD.Application.Interfaces;
using MecaControlRD.Domain.Entities;
using MecaControlRD.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MecaControlRD.Infrastructure.Repositories;

public class UsuarioRepository(
    IDbContextFactory<MecaControlDbContext> contextFactory
) : IUsuarioRepository
{
    public async Task<bool> Guardar(Usuario usuario)
    {
        if (!await Existe(usuario.UsuarioId))
            return await Insertar(usuario);

        return await Modificar(usuario);
    }

    private async Task<bool> Existe(int usuarioId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Usuarios
            .AnyAsync(u => u.UsuarioId == usuarioId);
    }

    private async Task<bool> Insertar(Usuario usuario)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        contexto.Usuarios.Add(usuario);

        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Usuario usuario)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        contexto.Usuarios.Update(usuario);

        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Usuario?> Buscar(int usuarioId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Usuarios
            .FirstOrDefaultAsync(u => u.UsuarioId == usuarioId);
    }

    public async Task<List<Usuario>> GetList(
        Expression<Func<Usuario, bool>> criterio)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Usuarios
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> Eliminar(int usuarioId)
    {
        await using var contexto =
            await contextFactory.CreateDbContextAsync();

        return await contexto.Usuarios
            .Where(u => u.UsuarioId == usuarioId)
            .ExecuteDeleteAsync() > 0;
    }
}