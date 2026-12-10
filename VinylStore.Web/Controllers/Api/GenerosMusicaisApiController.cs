using Microsoft.AspNetCore.Mvc;
using VinylStore.Application.Services;
using VinylStore.Domain.Entities;

namespace VinylStore.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class GenerosMusicaisController(GeneroMusicalService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GeneroMusical>>> GetAll() => Ok(await service.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GeneroMusical>> GetById(int id)
    {
        var genero = await service.BuscarAsync(id);
        return genero is null ? NotFound() : Ok(genero);
    }

    [HttpPost]
    public async Task<ActionResult<GeneroMusical>> Create(GeneroMusical genero)
    {
        try
        {
            await service.CriarAsync(genero);
            return CreatedAtAction(nameof(GetById), new { id = genero.Id }, genero);
        }
        catch (ArgumentException ex) { return BadRequest(new { erro = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, GeneroMusical genero)
    {
        if (id != genero.Id) return BadRequest();
        try { return await service.AtualizarAsync(genero) ? NoContent() : NotFound(); }
        catch (ArgumentException ex) { return BadRequest(new { erro = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var resultado = await service.ExcluirAsync(id);
        return resultado.Sucesso ? NoContent() : resultado.Erro?.Contains("não encontrado", StringComparison.OrdinalIgnoreCase) == true
            ? NotFound() : Conflict(new { erro = resultado.Erro });
    }
}
