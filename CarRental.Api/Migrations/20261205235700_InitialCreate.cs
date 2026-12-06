using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarRental.Api.Migrations;

/// <inheritdoc />
public partial class _20261205235700_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Auto",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Marca = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Modelo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Precio = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                Año = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Auto", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Usuario",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                NombreDeUsuario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Usuario", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Alquiler",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UsuarioId = table.Column<int>(type: "int", nullable: false),
                AutoId = table.Column<int>(type: "int", nullable: false),
                FechaDeInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                FechaDeFin = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Alquiler", x => x.Id);
                table.ForeignKey(
                    name: "FK_Alquiler_Auto_AutoId",
                    column: x => x.AutoId,
                    principalTable: "Auto",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Alquiler_Usuario_UsuarioId",
                    column: x => x.UsuarioId,
                    principalTable: "Usuario",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Alquiler_AutoId",
            table: "Alquiler",
            column: "AutoId");

        migrationBuilder.CreateIndex(
            name: "IX_Alquiler_UsuarioId",
            table: "Alquiler",
            column: "UsuarioId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Alquiler");

        migrationBuilder.DropTable(
            name: "Auto");

        migrationBuilder.DropTable(
            name: "Usuario");
    }
}
