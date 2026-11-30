using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace proyecto_renta.Migrations
{
    /// <inheritdoc />
    public partial class AgregarControlEntregaDevolucion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EstadoDeposito",
                table: "Rentas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EstadoDevolucion",
                table: "Rentas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EstadoEntrega",
                table: "Rentas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaDevolucionReal",
                table: "Rentas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEntregaReal",
                table: "Rentas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaRevisionDeposito",
                table: "Rentas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MontoDevueltoDeposito",
                table: "Rentas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MontoRetenidoDeposito",
                table: "Rentas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ObservacionesDevolucion",
                table: "Rentas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EstadoDeposito",
                table: "Rentas");

            migrationBuilder.DropColumn(
                name: "EstadoDevolucion",
                table: "Rentas");

            migrationBuilder.DropColumn(
                name: "EstadoEntrega",
                table: "Rentas");

            migrationBuilder.DropColumn(
                name: "FechaDevolucionReal",
                table: "Rentas");

            migrationBuilder.DropColumn(
                name: "FechaEntregaReal",
                table: "Rentas");

            migrationBuilder.DropColumn(
                name: "FechaRevisionDeposito",
                table: "Rentas");

            migrationBuilder.DropColumn(
                name: "MontoDevueltoDeposito",
                table: "Rentas");

            migrationBuilder.DropColumn(
                name: "MontoRetenidoDeposito",
                table: "Rentas");

            migrationBuilder.DropColumn(
                name: "ObservacionesDevolucion",
                table: "Rentas");
        }
    }
}
