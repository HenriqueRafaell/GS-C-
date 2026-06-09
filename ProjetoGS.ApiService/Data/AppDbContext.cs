using Microsoft.EntityFrameworkCore;
using ProjetoGS.ApiService.Models;

namespace ProjetoGS.ApiService.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Tecnologia> Tecnologias { get; set; }
    public DbSet<CategoriaImpacto> CategoriasImpacto { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CategoriaImpacto>().HasData(
            new CategoriaImpacto { Id = 1, Nome = "Saúde", Descricao = "Tecnologias aplicadas à medicina e bem-estar" },
            new CategoriaImpacto { Id = 2, Nome = "Agricultura", Descricao = "Inovações no agronegócio e monitoramento de culturas" },
            new CategoriaImpacto { Id = 3, Nome = "Consumo", Descricao = "Produtos derivados para o mercado consumidor" },
            new CategoriaImpacto { Id = 4, Nome = "Meio Ambiente", Descricao = "Monitoramento climático e preservação ambiental" },
            new CategoriaImpacto { Id = 5, Nome = "Comunicações", Descricao = "Telecomunicações e conectividade via satélite" }
        );

        modelBuilder.Entity<Tecnologia>().HasData(
            new Tecnologia { Id = 1, Nome = "Espuma Viscoelástica", Descricao = "Desenvolvida para absorver impactos em assentos de astronautas, hoje usada em colchões e almofadas ortopédicas.", MissaoOrigem = "Programa Apollo", AnoDerivacao = 1966, Agencia = "NASA", CategoriaImpactoId = 3, DataCadastro = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Tecnologia { Id = 2, Nome = "Purificador de Água", Descricao = "Sistema de filtragem e purificação criado para garantir água potável em missões espaciais.", MissaoOrigem = "Estação Espacial Internacional", AnoDerivacao = 1972, Agencia = "NASA", CategoriaImpactoId = 1, DataCadastro = new DateTime(2024, 1, 2, 0, 0, 0, DateTimeKind.Utc) },
            new Tecnologia { Id = 3, Nome = "Sensor CMOS", Descricao = "Sensor de imagem desenvolvido para câmeras de satélites, hoje presente em smartphones.", MissaoOrigem = "Satélites de Observação", AnoDerivacao = 1993, Agencia = "NASA/JPL", CategoriaImpactoId = 3, DataCadastro = new DateTime(2024, 1, 3, 0, 0, 0, DateTimeKind.Utc) },
            new Tecnologia { Id = 4, Nome = "Monitoramento de Plantações via Satélite", Descricao = "Uso de imagens de satélite para análise de saúde de culturas e otimização de irrigação.", MissaoOrigem = "Landsat", AnoDerivacao = 1972, Agencia = "NASA/USGS", CategoriaImpactoId = 2, DataCadastro = new DateTime(2024, 1, 4, 0, 0, 0, DateTimeKind.Utc) },
            new Tecnologia { Id = 5, Nome = "GPS de Alta Precisão", Descricao = "Sistema global de posicionamento por satélite com precisão centimétrica para uso agrícola e logístico.", MissaoOrigem = "Programa NAVSTAR", AnoDerivacao = 1978, Agencia = "DoD/NASA", CategoriaImpactoId = 2, DataCadastro = new DateTime(2024, 1, 5, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}
