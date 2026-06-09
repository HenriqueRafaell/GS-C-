using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814

namespace ProjetoGS.ApiService.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CategoriasImpacto",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", 1),
                    Nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriasImpacto", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", 1),
                    Nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    SenhaHash = table.Column<string>(type: "longtext", nullable: false),
                    Perfil = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    DataCadastro = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tecnologias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", 1),
                    Nome = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Descricao = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false),
                    MissaoOrigem = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    AnoDerivacao = table.Column<int>(type: "int", nullable: false),
                    Agencia = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    DataCadastro = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    CategoriaImpactoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tecnologias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tecnologias_CategoriasImpacto_CategoriaImpactoId",
                        column: x => x.CategoriaImpactoId,
                        principalTable: "CategoriasImpacto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "CategoriasImpacto",
                columns: new[] { "Id", "Descricao", "Nome" },
                values: new object[,]
                {
                    { 1, "Tecnologias aplicadas à medicina e bem-estar", "Saúde" },
                    { 2, "Inovações no agronegócio e monitoramento de culturas", "Agricultura" },
                    { 3, "Produtos derivados para o mercado consumidor", "Consumo" },
                    { 4, "Monitoramento climático e preservação ambiental", "Meio Ambiente" },
                    { 5, "Telecomunicações e conectividade via satélite", "Comunicações" }
                });

            migrationBuilder.InsertData(
                table: "Tecnologias",
                columns: new[] { "Id", "Agencia", "AnoDerivacao", "CategoriaImpactoId", "DataCadastro", "Descricao", "MissaoOrigem", "Nome" },
                values: new object[,]
                {
                    { 1, "NASA", 1966, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Desenvolvida para absorver impactos em assentos de astronautas, hoje usada em colchões e almofadas ortopédicas.", "Programa Apollo", "Espuma Viscoelástica" },
                    { 2, "NASA", 1972, 1, new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Sistema de filtragem e purificação criado para garantir água potável em missões espaciais.", "Estação Espacial Internacional", "Purificador de Água" },
                    { 3, "NASA/JPL", 1993, 3, new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Sensor de imagem desenvolvido para câmeras de satélites, hoje presente em smartphones.", "Satélites de Observação", "Sensor CMOS" },
                    { 4, "NASA/USGS", 1972, 2, new DateTime(2024, 1, 4, 0, 0, 0, 0, DateTimeKind.Utc), "Uso de imagens de satélite para análise de saúde de culturas e otimização de irrigação.", "Landsat", "Monitoramento de Plantações via Satélite" },
                    { 5, "DoD/NASA", 1978, 2, new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Sistema global de posicionamento por satélite com precisão centimétrica para uso agrícola e logístico.", "Programa NAVSTAR", "GPS de Alta Precisão" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tecnologias_CategoriaImpactoId",
                table: "Tecnologias",
                column: "CategoriaImpactoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Tecnologias");
            migrationBuilder.DropTable(name: "Usuarios");
            migrationBuilder.DropTable(name: "CategoriasImpacto");
        }
    }
}
