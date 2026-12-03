using Microsoft.AspNetCore.Mvc;
using MecaControlRD.Domain.Entities;
using MecaControlRD.Application.Services;

namespace MecaControlRD.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PagosController(PagoService pagoService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var resultado = await pagoService.GetList(p => true);
        return Ok(resultado);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, Pago pago)
    {
        if (id != pago.PagoId)
        {
            return BadRequest("El ID no coincide.");
        }

        var resultado = await pagoService.Guardar(pago);

        return Ok(resultado);
    }
    [HttpPost]
    public async Task<IActionResult> Post(Pago pago)
    {
        var resultado = await pagoService.Guardar(pago);
        return Ok(resultado);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var resultado = await pagoService.Eliminar(id);
        return Ok(resultado);
    }
}