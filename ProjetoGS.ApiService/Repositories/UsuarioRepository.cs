using Microsoft.EntityFrameworkCore;
using ProjetoGS.ApiService.Data;
using ProjetoGS.ApiService.Models;

namespace ProjetoGS.ApiService.Repositories;

public class UsuarioRepository(AppDbContext context) : IUsuarioRepository
{
    public async Task<Usuario?> GetByEmailAsync(string email) =>
        await context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<Usuario?> GetByIdAsync(int id) =>
        await context.Usuarios.FindAsync(id);

    public async Task<Usuario> CreateAsync(Usuario usuario)
    {
        usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(usuario.SenhaHash);
        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();
        return usuario;
    }

    public async Task<bool> ValidarSenhaAsync(string email, string senha)
    {
        var usuario = await GetByEmailAsync(email);
        if (usuario is null) return false;
        return BCrypt.Net.BCrypt.Verify(senha, usuario.SenhaHash);
    }
}
