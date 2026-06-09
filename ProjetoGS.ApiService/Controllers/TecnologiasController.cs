using Microsoft.AspNetCore.Mvc;
using ProjetoGS.ApiService.DTOs;
using ProjetoGS.ApiService.Models;
using ProjetoGS.ApiService.Repositories;

namespace ProjetoGS.ApiService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TecnologiasController(ITecnologiaRepository repo) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TecnologiaDto>>> GetAll() =>
        Ok((await repo.GetAllAsync()).Select(ToDto));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TecnologiaDto>> GetById(int id)
    {
        var t = await repo.GetByIdAsync(id);
        return t is null ? NotFound() : Ok(ToDto(t));
    }

    [HttpPost]
    public async Task<ActionResult<TecnologiaDto>> Create([FromBody] TecnologiaCreateDto dto)
    {
        var tecnologia = new Tecnologia
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            MissaoOrigem = dto.MissaoOrigem,
            AnoDerivacao = dto.AnoDerivacao,
            Agencia = dto.Agencia,
            CategoriaImpactoId = dto.CategoriaImpactoId
        };
        var created = await repo.CreateAsync(tecnologia);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, ToDto(created));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TecnologiaDto>> Update(int id, [FromBody] TecnologiaCreateDto dto)
    {
        var tecnologia = new Tecnologia
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            MissaoOrigem = dto.MissaoOrigem,
            AnoDerivacao = dto.AnoDerivacao,
            Agencia = dto.Agencia,
            CategoriaImpactoId = dto.CategoriaImpactoId
        };
        var updated = await repo.UpdateAsync(id, tecnologia);
        return updated is null ? NotFound() : Ok(ToDto(updated));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await repo.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("stats")]
    public async Task<ActionResult<StatsDto>> GetStats()
    {
        var todos = await repo.GetAllAsync();
        var lista = todos.ToList();
        var porCategoria = await repo.GetStatsPorCategoriaAsync();

        var stats = new StatsDto
        {
            TotalTecnologias = lista.Count,
            TotalMissoes = lista.Select(t => t.MissaoOrigem).Distinct().Count(),
            TotalSetores = porCategoria.Count,
            TecnologiasPorCategoria = porCategoria
        };
        return Ok(stats);
    }

    [HttpGet("recentes")]
    public async Task<ActionResult<IEnumerable<TecnologiaDto>>> GetRecentes([FromQuery] int count = 5) =>
        Ok((await repo.GetRecentesAsync(count)).Select(ToDto));

    private static TecnologiaDto ToDto(Tecnologia t) => new()
    {
        Id = t.Id,
        Nome = t.Nome,
        Descricao = t.Descricao,
        MissaoOrigem = t.MissaoOrigem,
        AnoDerivacao = t.AnoDerivacao,
        Agencia = t.Agencia,
        DataCadastro = t.DataCadastro,
        CategoriaImpactoId = t.CategoriaImpactoId,
        CategoriaNome = t.CategoriaImpacto?.Nome ?? string.Empty
    };
}
