using Microsoft.AspNetCore.Mvc;
using VinylStore.Application.Services;
using VinylStore.Domain.Entities;

namespace VinylStore.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class DiscosController(DiscoService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Disco>>> GetAll() => Ok(await service.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Disco>> GetById(int id)
    {
        var disco = await service.BuscarAsync(id);
        return disco is null ? NotFound() : Ok(disco);
    }

    [HttpPost]
    public async Task<ActionResult<Disco>> Create(Disco disco)
    {
        try
        {
            await service.CriarAsync(disco);
            return CreatedAtAction(nameof(GetById), new { id = disco.Id }, disco);
        }
        catch (ArgumentException ex) { return BadRequest(new { erro = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Disco disco)
    {
        if (id != disco.Id) return BadRequest(new { erro = "O ID da URL deve ser igual ao ID do objeto." });
        try
        {
            var atualizado = await service.AtualizarAsync(disco);
            return atualizado ? NoContent() : NotFound();
        }
        catch (ArgumentException ex) { return BadRequest(new { erro = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await service.ExcluirAsync(id) ? NoContent() : NotFound();
}
