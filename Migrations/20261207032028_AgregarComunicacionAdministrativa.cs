using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace proyecto_renta.Migrations
{
    /// <inheritdoc />
    public partial class AgregarComunicacionAdministrativa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConversacionesAdministrativas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PropietarioId = table.Column<int>(type: "int", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaUltimoMensaje = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConversacionesAdministrativas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConversacionesAdministrativas_Usuarios_PropietarioId",
                        column: x => x.PropietarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MensajesAdministrativos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConversacionAdministrativaId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Mensaje = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    FechaEnvio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Leido = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MensajesAdministrativos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MensajesAdministrativos_ConversacionesAdministrativas_ConversacionAdministrativaId",
                        column: x => x.ConversacionAdministrativaId,
                        principalTable: "ConversacionesAdministrativas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MensajesAdministrativos_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConversacionesAdministrativas_PropietarioId",
                table: "ConversacionesAdministrativas",
                column: "PropietarioId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MensajesAdministrativos_ConversacionAdministrativaId",
                table: "MensajesAdministrativos",
                column: "ConversacionAdministrativaId");

            migrationBuilder.CreateIndex(
                name: "IX_MensajesAdministrativos_UsuarioId",
                table: "MensajesAdministrativos",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MensajesAdministrativos");

            migrationBuilder.DropTable(
                name: "ConversacionesAdministrativas");
        }
    }
}
