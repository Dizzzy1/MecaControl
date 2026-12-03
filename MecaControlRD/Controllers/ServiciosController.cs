using Microsoft.AspNetCore.Mvc;
using MecaControlRD.Domain.Entities;
using MecaControlRD.Application.Services;

namespace MecaControlRD.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiciosController(ServicioService servicioService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var resultado = await servicioService.GetList(s => true);
        return Ok(resultado);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, Servicio servicio)
    {
        if (id != servicio.ServiciosId)
        {
            return BadRequest("El ID no coincide.");
        }

        var resultado = await servicioService.Guardar(servicio);

        return Ok(resultado);
    }

    [HttpPost]
    public async Task<IActionResult> Post(Servicio servicio)
    {
        var resultado = await servicioService.Guardar(servicio);
        return Ok(resultado);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var resultado = await servicioService.Eliminar(id);
        return Ok(resultado);
    }
}