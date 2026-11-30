using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace proyecto_renta.Migrations
{
    public partial class CorregirFechasProgramadasPagosPropietarios : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                SET DATEFIRST 7;

                DECLARE @Hoy DATE = CAST(GETDATE() AS DATE);

                DECLARE @ProximoViernes DATE =
                    DATEADD(
                        DAY,
                        CASE
                            WHEN DATEPART(WEEKDAY, @Hoy) = 6 THEN 7
                            ELSE (6 - DATEPART(WEEKDAY, @Hoy) + 7) % 7
                        END,
                        @Hoy
                    );

                UPDATE PagosPropietarios
                SET FechaProgramada =
                    CASE
                        WHEN Estado = 'Pagado' AND FechaPago IS NOT NULL
                            THEN CAST(FechaPago AS DATE)
                        ELSE @ProximoViernes
                    END
                WHERE FechaProgramada = '0001-01-01';
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No se revierten las fechas corregidas para evitar perder información.
        }
    }
}