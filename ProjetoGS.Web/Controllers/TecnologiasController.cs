using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjetoGS.Web.Models;
using ProjetoGS.Web.Services;

namespace ProjetoGS.Web.Controllers;

[Authorize]
public class TecnologiasController(ApiService api) : Controller
{
    public async Task<IActionResult> Index()
    {
        var tecnologias = await api.GetTecnologiasAsync();
        return View(tecnologias);
    }

    public async Task<IActionResult> Details(int id)
    {
        var t = await api.GetTecnologiaAsync(id);
        return t is null ? NotFound() : View(t);
    }

    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Create()
    {
        var categorias = await api.GetCategoriasAsync();
        return View(new TecnologiaFormViewModel { Categorias = categorias });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Create(TecnologiaFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categorias = await api.GetCategoriasAsync();
            return View(model);
        }
        var ok = await api.CreateTecnologiaAsync(model);
        if (!ok)
        {
            ModelState.AddModelError("", "Erro ao criar tecnologia.");
            model.Categorias = await api.GetCategoriasAsync();
            return View(model);
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Edit(int id)
    {
        var t = await api.GetTecnologiaAsync(id);
        if (t is null) return NotFound();
        var categorias = await api.GetCategoriasAsync();
        return View(new TecnologiaFormViewModel
        {
            Id = t.Id,
            Nome = t.Nome,
            Descricao = t.Descricao,
            MissaoOrigem = t.MissaoOrigem,
            AnoDerivacao = t.AnoDerivacao,
            Agencia = t.Agencia,
            CategoriaImpactoId = t.CategoriaImpactoId,
            Categorias = categorias
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Edit(int id, TecnologiaFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categorias = await api.GetCategoriasAsync();
            return View(model);
        }
        var ok = await api.UpdateTecnologiaAsync(id, model);
        if (!ok)
        {
            ModelState.AddModelError("", "Erro ao atualizar tecnologia.");
            model.Categorias = await api.GetCategoriasAsync();
            return View(model);
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        var t = await api.GetTecnologiaAsync(id);
        return t is null ? NotFound() : View(t);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    [Authorize(Policy = "ApenasAdmin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await api.DeleteTecnologiaAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
