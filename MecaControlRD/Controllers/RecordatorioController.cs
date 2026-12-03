using Microsoft.AspNetCore.Mvc;
using MecaControlRD.Domain.Entities;
using MecaControlRD.Application.Services;

namespace MecaControlRD.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecordatoriosController(
    RecordatorioService recordatorioService
) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var resultado = await recordatorioService.GetList(r => true);
        return Ok(resultado);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, Recordatorio recordatorio)
    {
        if (id != recordatorio.RecordatorioId)
        {
            return BadRequest("El ID no coincide.");
        }

        var resultado = await recordatorioService.Guardar(recordatorio);

        return Ok(resultado);
    }

    [HttpPost]
    public async Task<IActionResult> Post(Recordatorio recordatorio)
    {
        var resultado = await recordatorioService.Guardar(recordatorio);
        return Ok(resultado);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var resultado = await recordatorioService.Eliminar(id);
        return Ok(resultado);
    }
}