using Microsoft.AspNetCore.Mvc;
using MecaControlRD.Domain.Entities;
using MecaControlRD.Application.Services;
using MecaControlRD.DTOs;

namespace MecaControlRD.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController(UsuarioService usuarioService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var resultado = await usuarioService.GetList(u => true);

        var usuarios = resultado.Value?
            .Select(u => new UsuarioDTO(
                u.UsuarioId,
                u.Nombre,
                u.Correo,
                u.Rol
            ));

        return Ok(usuarios);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, UsuarioDTO usuarioDTO)
    {
        if (id != usuarioDTO.UsuarioId)
            return BadRequest("El ID no coincide.");

        var resultado = await usuarioService.Buscar(id);

        if (resultado.Value == null)
            return NotFound("Usuario no encontrado.");

        var usuario = resultado.Value;

        usuario.Nombre = usuarioDTO.Nombre;
        usuario.Correo = usuarioDTO.Correo;
        usuario.Rol = usuarioDTO.Rol;

        var actualizado = await usuarioService.Guardar(usuario);

        if (!actualizado.IsSuccess)
            return BadRequest("No se pudo actualizar el usuario.");

        return Ok("Usuario actualizado correctamente.");
    }

    [HttpPost]
    public async Task<IActionResult> Post(Usuario usuario)
    {
        var resultado = await usuarioService.Guardar(usuario);
        return Ok(resultado);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var resultado = await usuarioService.Eliminar(id);
        return Ok(resultado);
    }
}