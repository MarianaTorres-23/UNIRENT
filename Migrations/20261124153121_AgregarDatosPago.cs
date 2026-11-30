using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace proyecto_renta.Migrations
{
    /// <inheritdoc />
    public partial class AgregarDatosPago : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ComprobantePago",
                table: "Rentas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EstadoPago",
                table: "Rentas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaPago",
                table: "Rentas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MetodoPago",
                table: "Rentas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReferenciaPago",
                table: "Rentas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ComprobantePago",
                table: "Rentas");

            migrationBuilder.DropColumn(
                name: "EstadoPago",
                table: "Rentas");

            migrationBuilder.DropColumn(
                name: "FechaPago",
                table: "Rentas");

            migrationBuilder.DropColumn(
                name: "MetodoPago",
                table: "Rentas");

            migrationBuilder.DropColumn(
                name: "ReferenciaPago",
                table: "Rentas");
        }
    }
}
