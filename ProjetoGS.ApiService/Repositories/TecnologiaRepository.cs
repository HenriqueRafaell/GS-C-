using Microsoft.EntityFrameworkCore;
using ProjetoGS.ApiService.Data;
using ProjetoGS.ApiService.Models;

namespace ProjetoGS.ApiService.Repositories;

public class TecnologiaRepository(AppDbContext context) : ITecnologiaRepository
{
    public async Task<IEnumerable<Tecnologia>> GetAllAsync() =>
        await context.Tecnologias.Include(t => t.CategoriaImpacto).OrderByDescending(t => t.DataCadastro).ToListAsync();

    public async Task<Tecnologia?> GetByIdAsync(int id) =>
        await context.Tecnologias.Include(t => t.CategoriaImpacto).FirstOrDefaultAsync(t => t.Id == id);

    public async Task<Tecnologia> CreateAsync(Tecnologia tecnologia)
    {
        tecnologia.DataCadastro = DateTime.UtcNow;
        context.Tecnologias.Add(tecnologia);
        await context.SaveChangesAsync();
        return tecnologia;
    }

    public async Task<Tecnologia?> UpdateAsync(int id, Tecnologia tecnologia)
    {
        var existing = await context.Tecnologias.FindAsync(id);
        if (existing is null) return null;

        existing.Nome = tecnologia.Nome;
        existing.Descricao = tecnologia.Descricao;
        existing.MissaoOrigem = tecnologia.MissaoOrigem;
        existing.AnoDerivacao = tecnologia.AnoDerivacao;
        existing.Agencia = tecnologia.Agencia;
        existing.CategoriaImpactoId = tecnologia.CategoriaImpactoId;
        await context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await context.Tecnologias.FindAsync(id);
        if (existing is null) return false;
        context.Tecnologias.Remove(existing);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Tecnologia>> GetRecentesAsync(int count = 5) =>
        await context.Tecnologias.Include(t => t.CategoriaImpacto).OrderByDescending(t => t.DataCadastro).Take(count).ToListAsync();

    public async Task<Dictionary<string, int>> GetStatsPorCategoriaAsync() =>
        await context.Tecnologias
            .Include(t => t.CategoriaImpacto)
            .GroupBy(t => t.CategoriaImpacto.Nome)
            .ToDictionaryAsync(g => g.Key, g => g.Count());
}
