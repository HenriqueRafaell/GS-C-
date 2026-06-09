using System.Net.Http.Json;
using ProjetoGS.Web.Models;

namespace ProjetoGS.Web.Services;

public class ApiService(HttpClient httpClient)
{
    public async Task<List<TecnologiaViewModel>> GetTecnologiasAsync()
    {
        var result = await httpClient.GetFromJsonAsync<List<TecnologiaViewModel>>("api/tecnologias");
        return result ?? [];
    }

    public async Task<TecnologiaViewModel?> GetTecnologiaAsync(int id) =>
        await httpClient.GetFromJsonAsync<TecnologiaViewModel>($"api/tecnologias/{id}");

    public async Task<List<TecnologiaViewModel>> GetRecentesAsync(int count = 5)
    {
        var result = await httpClient.GetFromJsonAsync<List<TecnologiaViewModel>>($"api/tecnologias/recentes?count={count}");
        return result ?? [];
    }

    public async Task<StatsViewModel?> GetStatsAsync() =>
        await httpClient.GetFromJsonAsync<StatsViewModel>("api/tecnologias/stats");

    public async Task<bool> CreateTecnologiaAsync(TecnologiaFormViewModel model)
    {
        var payload = new
        {
            model.Nome,
            model.Descricao,
            model.MissaoOrigem,
            model.AnoDerivacao,
            model.Agencia,
            model.CategoriaImpactoId
        };
        var response = await httpClient.PostAsJsonAsync("api/tecnologias", payload);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateTecnologiaAsync(int id, TecnologiaFormViewModel model)
    {
        var payload = new
        {
            model.Nome,
            model.Descricao,
            model.MissaoOrigem,
            model.AnoDerivacao,
            model.Agencia,
            model.CategoriaImpactoId
        };
        var response = await httpClient.PutAsJsonAsync($"api/tecnologias/{id}", payload);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteTecnologiaAsync(int id)
    {
        var response = await httpClient.DeleteAsync($"api/tecnologias/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<List<CategoriaViewModel>> GetCategoriasAsync()
    {
        var result = await httpClient.GetFromJsonAsync<List<CategoriaViewModel>>("api/categorias");
        return result ?? [];
    }

    public async Task<(bool sucesso, string? perfil, string? nome)> LoginAsync(string email, string senha)
    {
        var payload = new { Email = email, Senha = senha };
        var response = await httpClient.PostAsJsonAsync("api/usuarios/login", payload);
        if (!response.IsSuccessStatusCode) return (false, null, null);
        var usuario = await response.Content.ReadFromJsonAsync<UsuarioResponse>();
        return (true, usuario?.Perfil, usuario?.Nome);
    }

    public async Task<bool> CadastroAsync(CadastroViewModel model)
    {
        var payload = new
        {
            model.Nome,
            model.Email,
            Senha = model.Senha,
            model.Perfil
        };
        var response = await httpClient.PostAsJsonAsync("api/usuarios/cadastro", payload);
        return response.IsSuccessStatusCode;
    }

    private class UsuarioResponse
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Perfil { get; set; } = string.Empty;
    }
}
