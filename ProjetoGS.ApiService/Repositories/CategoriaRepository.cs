using Microsoft.EntityFrameworkCore;
using ProjetoGS.ApiService.Data;
using ProjetoGS.ApiService.Models;

namespace ProjetoGS.ApiService.Repositories;

public class CategoriaRepository(AppDbContext context) : ICategoriaRepository
{
    public async Task<IEnumerable<CategoriaImpacto>> GetAllAsync() =>
        await context.CategoriasImpacto.OrderBy(c => c.Nome).ToListAsync();

    public async Task<CategoriaImpacto?> GetByIdAsync(int id) =>
        await context.CategoriasImpacto.FindAsync(id);
}
