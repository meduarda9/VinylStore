using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VinylStore.Application.Services;
using VinylStore.Domain.Entities;

namespace VinylStore.Web.Controllers;

public class GenerosMusicaisController(GeneroMusicalService service) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await service.ListarAsync());
    }

    public IActionResult Create() => View(new GeneroMusical());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GeneroMusical genero)
    {
        if (!ModelState.IsValid) return View(genero);
        try { await service.CriarAsync(genero); return RedirectToAction(nameof(Index)); }
        catch (ArgumentException ex) { ModelState.AddModelError("", ex.Message); return View(genero); }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var genero = await service.BuscarAsync(id);
        return genero is null ? NotFound() : View(genero);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GeneroMusical genero)
    {
        if (id != genero.Id) return BadRequest();
        if (!ModelState.IsValid) return View(genero);
        try
        {
            if (!await service.AtualizarAsync(genero)) return NotFound();
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex) { ModelState.AddModelError("", ex.Message); return View(genero); }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var genero = await service.BuscarAsync(id);
        return genero is null ? NotFound() : View(genero);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var resultado = await service.ExcluirAsync(id);
        if (!resultado.Sucesso) TempData["Erro"] = resultado.Erro;
        return RedirectToAction(nameof(Index));
    }
}
