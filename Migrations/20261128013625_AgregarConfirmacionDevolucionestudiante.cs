using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace proyecto_renta.Migrations
{
    /// <inheritdoc />
    public partial class AgregarConfirmacionDevolucionestudiante : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EstadoConfirmacionEstudiante",
                table: "DevolucionesDepositos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaConfirmacionEstudiante",
                table: "DevolucionesDepositos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObservacionesEstudiante",
                table: "DevolucionesDepositos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EstadoConfirmacionEstudiante",
                table: "DevolucionesDepositos");

            migrationBuilder.DropColumn(
                name: "FechaConfirmacionEstudiante",
                table: "DevolucionesDepositos");

            migrationBuilder.DropColumn(
                name: "ObservacionesEstudiante",
                table: "DevolucionesDepositos");
        }
    }
}
