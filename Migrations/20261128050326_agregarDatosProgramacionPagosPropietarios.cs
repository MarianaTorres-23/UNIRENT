using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace proyecto_renta.Migrations
{
    /// <inheritdoc />
    public partial class agregarDatosProgramacionPagosPropietarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ReferenciaTransferencia",
                table: "PagosPropietarios",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "BancoDestino",
                table: "PagosPropietarios",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CLABEDestino",
                table: "PagosPropietarios",
                type: "nvarchar(18)",
                maxLength: 18,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaProgramada",
                table: "PagosPropietarios",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "NombreTitularDestino",
                table: "PagosPropietarios",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ObservacionesAdministrativas",
                table: "PagosPropietarios",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BancoDestino",
                table: "PagosPropietarios");

            migrationBuilder.DropColumn(
                name: "CLABEDestino",
                table: "PagosPropietarios");

            migrationBuilder.DropColumn(
                name: "FechaProgramada",
                table: "PagosPropietarios");

            migrationBuilder.DropColumn(
                name: "NombreTitularDestino",
                table: "PagosPropietarios");

            migrationBuilder.DropColumn(
                name: "ObservacionesAdministrativas",
                table: "PagosPropietarios");

            migrationBuilder.AlterColumn<string>(
                name: "ReferenciaTransferencia",
                table: "PagosPropietarios",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);
        }
    }
}
