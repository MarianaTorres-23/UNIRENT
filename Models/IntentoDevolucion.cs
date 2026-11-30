namespace proyecto_renta.Models;

public class IntentoDevolucion
{
    public int Id { get; set; }

    public int DevolucionDepositoId { get; set; }
    public DevolucionDeposito? DevolucionDeposito { get; set; }

    public decimal Monto { get; set; }

    public DateTime FechaIntento { get; set; } = DateTime.Now;

    public string ReferenciaTransferencia { get; set; } = "";

    public string Estado { get; set; } = "Pendiente";

    public string Observaciones { get; set; } = "";
}