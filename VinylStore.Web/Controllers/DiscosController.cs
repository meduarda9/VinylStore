using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VinylStore.Application.Services;
using VinylStore.Domain.Entities;

namespace VinylStore.Web.Controllers;

public class DiscosController(DiscoService discos, GeneroMusicalService generos) : Controller
{
    public async Task<IActionResult> Index() => View(await discos.ListarAsync());

    public async Task<IActionResult> Create()
    {
        await CarregarGenerosAsync();
        return View(new Disco());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Disco disco)
    {
        if (!ModelState.IsValid) { await CarregarGenerosAsync(disco.GeneroMusicalId); return View(disco); }
        try { await discos.CriarAsync(disco); return RedirectToAction(nameof(Index)); }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("", ex.Message);
            await CarregarGenerosAsync(disco.GeneroMusicalId);
            return View(disco);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var disco = await discos.BuscarAsync(id);
        if (disco is null) return NotFound();
        await CarregarGenerosAsync(disco.GeneroMusicalId);
        return View(disco);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Disco disco)
    {
        if (id != disco.Id) return BadRequest();
        if (!ModelState.IsValid) { await CarregarGenerosAsync(disco.GeneroMusicalId); return View(disco); }
        try
        {
            if (!await discos.AtualizarAsync(disco)) return NotFound();
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("", ex.Message);
            await CarregarGenerosAsync(disco.GeneroMusicalId);
            return View(disco);
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var disco = await discos.BuscarAsync(id);
        return disco is null ? NotFound() : View(disco);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await discos.ExcluirAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task CarregarGenerosAsync(int? selecionado = null)
    {
        var lista = await generos.ListarAsync();
        ViewBag.GeneroMusicalId = new SelectList(lista, "Id", "Nome", selecionado);
    }
}
