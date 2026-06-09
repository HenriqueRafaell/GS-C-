using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using ProjetoGS.ApiService.Data;

#nullable disable

namespace ProjetoGS.ApiService.Migrations
{
    [DbContext(typeof(AppDbContext))]
    partial class AppDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "9.0.5")
                .HasAnnotation("Relational:MaxIdentifierLength", 64);

            modelBuilder.Entity("ProjetoGS.ApiService.Models.CategoriaImpacto", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int").HasAnnotation("MySql:ValueGenerationStrategy", 1);
                b.Property<string>("Descricao").IsRequired().HasMaxLength(300).HasColumnType("varchar(300)");
                b.Property<string>("Nome").IsRequired().HasMaxLength(100).HasColumnType("varchar(100)");
                b.HasKey("Id");
                b.ToTable("CategoriasImpacto");
                b.HasData(
                    new { Id = 1, Descricao = "Tecnologias aplicadas à medicina e bem-estar", Nome = "Saúde" },
                    new { Id = 2, Descricao = "Inovações no agronegócio e monitoramento de culturas", Nome = "Agricultura" },
                    new { Id = 3, Descricao = "Produtos derivados para o mercado consumidor", Nome = "Consumo" },
                    new { Id = 4, Descricao = "Monitoramento climático e preservação ambiental", Nome = "Meio Ambiente" },
                    new { Id = 5, Descricao = "Telecomunicações e conectividade via satélite", Nome = "Comunicações" });
            });

            modelBuilder.Entity("ProjetoGS.ApiService.Models.Tecnologia", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int").HasAnnotation("MySql:ValueGenerationStrategy", 1);
                b.Property<string>("Agencia").IsRequired().HasMaxLength(100).HasColumnType("varchar(100)");
                b.Property<int>("AnoDerivacao").HasColumnType("int");
                b.Property<int>("CategoriaImpactoId").HasColumnType("int");
                b.Property<DateTime>("DataCadastro").HasColumnType("datetime(6)");
                b.Property<string>("Descricao").IsRequired().HasMaxLength(500).HasColumnType("varchar(500)");
                b.Property<string>("MissaoOrigem").IsRequired().HasMaxLength(200).HasColumnType("varchar(200)");
                b.Property<string>("Nome").IsRequired().HasMaxLength(150).HasColumnType("varchar(150)");
                b.HasKey("Id");
                b.HasIndex("CategoriaImpactoId");
                b.ToTable("Tecnologias");
                b.HasData(
                    new { Id = 1, Agencia = "NASA", AnoDerivacao = 1966, CategoriaImpactoId = 3, DataCadastro = new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), Descricao = "Desenvolvida para absorver impactos em assentos de astronautas, hoje usada em colchões e almofadas ortopédicas.", MissaoOrigem = "Programa Apollo", Nome = "Espuma Viscoelástica" },
                    new { Id = 2, Agencia = "NASA", AnoDerivacao = 1972, CategoriaImpactoId = 1, DataCadastro = new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), Descricao = "Sistema de filtragem e purificação criado para garantir água potável em missões espaciais.", MissaoOrigem = "Estação Espacial Internacional", Nome = "Purificador de Água" },
                    new { Id = 3, Agencia = "NASA/JPL", AnoDerivacao = 1993, CategoriaImpactoId = 3, DataCadastro = new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), Descricao = "Sensor de imagem desenvolvido para câmeras de satélites, hoje presente em smartphones.", MissaoOrigem = "Satélites de Observação", Nome = "Sensor CMOS" },
                    new { Id = 4, Agencia = "NASA/USGS", AnoDerivacao = 1972, CategoriaImpactoId = 2, DataCadastro = new DateTime(2024, 1, 4, 0, 0, 0, 0, DateTimeKind.Utc), Descricao = "Uso de imagens de satélite para análise de saúde de culturas e otimização de irrigação.", MissaoOrigem = "Landsat", Nome = "Monitoramento de Plantações via Satélite" },
                    new { Id = 5, Agencia = "DoD/NASA", AnoDerivacao = 1978, CategoriaImpactoId = 2, DataCadastro = new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Utc), Descricao = "Sistema global de posicionamento por satélite com precisão centimétrica para uso agrícola e logístico.", MissaoOrigem = "Programa NAVSTAR", Nome = "GPS de Alta Precisão" });
            });

            modelBuilder.Entity("ProjetoGS.ApiService.Models.Usuario", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int").HasAnnotation("MySql:ValueGenerationStrategy", 1);
                b.Property<DateTime>("DataCadastro").HasColumnType("datetime(6)");
                b.Property<string>("Email").IsRequired().HasMaxLength(150).HasColumnType("varchar(150)");
                b.Property<string>("Nome").IsRequired().HasMaxLength(100).HasColumnType("varchar(100)");
                b.Property<string>("Perfil").IsRequired().HasMaxLength(50).HasColumnType("varchar(50)");
                b.Property<string>("SenhaHash").IsRequired().HasColumnType("longtext");
                b.HasKey("Id");
                b.ToTable("Usuarios");
            });

            modelBuilder.Entity("ProjetoGS.ApiService.Models.Tecnologia", b =>
            {
                b.HasOne("ProjetoGS.ApiService.Models.CategoriaImpacto", "CategoriaImpacto")
                    .WithMany("Tecnologias")
                    .HasForeignKey("CategoriaImpactoId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
                b.Navigation("CategoriaImpacto");
            });

            modelBuilder.Entity("ProjetoGS.ApiService.Models.CategoriaImpacto", b =>
            {
                b.Navigation("Tecnologias");
            });
#pragma warning restore 612, 618
        }
    }
}
