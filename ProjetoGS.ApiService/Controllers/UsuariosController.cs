using Microsoft.AspNetCore.Mvc;
using ProjetoGS.ApiService.DTOs;
using ProjetoGS.ApiService.Models;
using ProjetoGS.ApiService.Repositories;

namespace ProjetoGS.ApiService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController(IUsuarioRepository repo) : ControllerBase
{
    [HttpPost("cadastro")]
    public async Task<ActionResult<UsuarioResponseDto>> Cadastro([FromBody] UsuarioCadastroDto dto)
    {
        var existente = await repo.GetByEmailAsync(dto.Email);
        if (existente is not null)
            return Conflict(new { mensagem = "E-mail já cadastrado." });

        var usuario = new Usuario
        {
            Nome = dto.Nome,
            Email = dto.Email,
            SenhaHash = dto.Senha,
            Perfil = dto.Perfil
        };
        var criado = await repo.CreateAsync(usuario);
        return CreatedAtAction(nameof(GetById), new { id = criado.Id }, ToDto(criado));
    }

    [HttpPost("login")]
    public async Task<ActionResult<UsuarioResponseDto>> Login([FromBody] UsuarioLoginDto dto)
    {
        var valido = await repo.ValidarSenhaAsync(dto.Email, dto.Senha);
        if (!valido) return Unauthorized(new { mensagem = "Credenciais inválidas." });

        var usuario = await repo.GetByEmailAsync(dto.Email);
        return Ok(ToDto(usuario!));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UsuarioResponseDto>> GetById(int id)
    {
        var u = await repo.GetByIdAsync(id);
        return u is null ? NotFound() : Ok(ToDto(u));
    }

    private static UsuarioResponseDto ToDto(Usuario u) => new()
    {
        Id = u.Id,
        Nome = u.Nome,
        Email = u.Email,
        Perfil = u.Perfil
    };
}
