using Microsoft.AspNetCore.Mvc;
using MecaControlRD.Domain.Entities;
using MecaControlRD.Application.Services;

namespace MecaControlRD.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrabajosController(TrabajoService trabajoService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var resultado = await trabajoService.GetList(t => true);
        return Ok(resultado);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, Trabajo trabajo)
    {
        if (id != trabajo.TrabajoId)
        {
            return BadRequest("El ID no coincide.");
        }

        var resultado = await trabajoService.Guardar(trabajo);

        return Ok(resultado);
    }
    [HttpPost]
    public async Task<IActionResult> Post(Trabajo trabajo)
    {
        var resultado = await trabajoService.Guardar(trabajo);
        return Ok(resultado);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var resultado = await trabajoService.Eliminar(id);
        return Ok(resultado);
    }
}