using Microsoft.AspNetCore.Mvc;
using ProjetoGS.ApiService.Models;
using ProjetoGS.ApiService.Repositories;

namespace ProjetoGS.ApiService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController(ICategoriaRepository repo) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaImpacto>>> GetAll() =>
        Ok(await repo.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoriaImpacto>> GetById(int id)
    {
        var c = await repo.GetByIdAsync(id);
        return c is null ? NotFound() : Ok(c);
    }
}
