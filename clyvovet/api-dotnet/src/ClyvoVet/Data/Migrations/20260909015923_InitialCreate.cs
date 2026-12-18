using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClyvoVet.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CLINICAS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    NOME = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    ENDERECO = table.Column<string>(type: "NVARCHAR2(400)", maxLength: 400, nullable: false),
                    TELEFONE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CLINICAS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TUTORES",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    NOME = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    EMAIL = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    TELEFONE = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TUTORES", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PETS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    NOME = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    ESPECIE = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    RACA = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    DATA_NASCIMENTO = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    PESO = table.Column<decimal>(type: "NUMBER(8,3)", nullable: false),
                    TUTOR_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PETS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PETS_TUTORES_TUTOR_ID",
                        column: x => x.TUTOR_ID,
                        principalTable: "TUTORES",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ALERTAS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    TIPO = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    MENSAGEM = table.Column<string>(type: "NVARCHAR2(1000)", maxLength: 1000, nullable: false),
                    DATA_ALERTA = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    LIDO = table.Column<bool>(type: "BOOLEAN", nullable: false, defaultValue: false),
                    PET_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ALERTAS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ALERTAS_PETS_PET_ID",
                        column: x => x.PET_ID,
                        principalTable: "PETS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CONSULTAS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    PET_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    CLINICA_ID = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    DATA_CONSULTA = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    OBSERVACOES = table.Column<string>(type: "NVARCHAR2(2000)", maxLength: 2000, nullable: false),
                    STATUS = table.Column<string>(type: "NVARCHAR2(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CONSULTAS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CONSULTAS_CLINICAS_CLINICA_ID",
                        column: x => x.CLINICA_ID,
                        principalTable: "CLINICAS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CONSULTAS_PETS_PET_ID",
                        column: x => x.PET_ID,
                        principalTable: "PETS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MEDICAMENTOS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    NOME = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    DOSAGEM = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    FREQUENCIA = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    DATA_INICIO = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    DATA_FIM = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    PET_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEDICAMENTOS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MEDICAMENTOS_PETS_PET_ID",
                        column: x => x.PET_ID,
                        principalTable: "PETS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VACINAS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    NOME = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    DATA_APLICACAO = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    PROXIMA_DOSE = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    PET_ID = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VACINAS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_VACINAS_PETS_PET_ID",
                        column: x => x.PET_ID,
                        principalTable: "PETS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "CLINICAS",
                columns: new[] { "ID", "ENDERECO", "NOME", "TELEFONE" },
                values: new object[,]
                {
                    { 1, "Rua das Flores, 123 - SP", "Clínica VetCare", "1133330001" },
                    { 2, "Av. Paulista, 456 - SP", "Hospital Pet Life", "1133330002" }
                });

            migrationBuilder.InsertData(
                table: "TUTORES",
                columns: new[] { "ID", "EMAIL", "NOME", "TELEFONE" },
                values: new object[,]
                {
                    { 1, "maria@email.com", "Maria Silva", "11999990001" },
                    { 2, "joao@email.com", "João Souza", "11999990002" }
                });

            migrationBuilder.InsertData(
                table: "PETS",
                columns: new[] { "ID", "DATA_NASCIMENTO", "ESPECIE", "NOME", "PESO", "RACA", "TUTOR_ID" },
                values: new object[,]
                {
                    { 1, new DateTime(2020, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cão", "Rex", 28.5m, "Labrador", 1 },
                    { 2, new DateTime(2021, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gato", "Mia", 4.2m, "Siamês", 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ALERTAS_PET_ID",
                table: "ALERTAS",
                column: "PET_ID");

            migrationBuilder.CreateIndex(
                name: "IX_CONSULTAS_CLINICA_ID",
                table: "CONSULTAS",
                column: "CLINICA_ID");

            migrationBuilder.CreateIndex(
                name: "IX_CONSULTAS_PET_ID",
                table: "CONSULTAS",
                column: "PET_ID");

            migrationBuilder.CreateIndex(
                name: "IX_MEDICAMENTOS_PET_ID",
                table: "MEDICAMENTOS",
                column: "PET_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PETS_TUTOR_ID",
                table: "PETS",
                column: "TUTOR_ID");

            migrationBuilder.CreateIndex(
                name: "IX_VACINAS_PET_ID",
                table: "VACINAS",
                column: "PET_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ALERTAS");

            migrationBuilder.DropTable(
                name: "CONSULTAS");

            migrationBuilder.DropTable(
                name: "MEDICAMENTOS");

            migrationBuilder.DropTable(
                name: "VACINAS");

            migrationBuilder.DropTable(
                name: "CLINICAS");

            migrationBuilder.DropTable(
                name: "PETS");

            migrationBuilder.DropTable(
                name: "TUTORES");
        }
    }
}
