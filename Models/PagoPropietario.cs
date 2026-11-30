namespace proyecto_renta.Models;

public class PagoPropietario
{
    public int Id { get; set; }

    // Renta que generó la ganancia
    public int RentaId { get; set; }
    public Renta? Renta { get; set; }

    // Propietario que recibirá el pago
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    // Desglose del dinero
    public decimal MontoRenta { get; set; }
    public decimal ComisionUniRent { get; set; }
    public decimal MontoPropietario { get; set; }

    // Seguimiento del pago
    public string Estado { get; set; } = "Pendiente de pago";

    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    // Viernes programado para realizar el pago
    public DateTime FechaProgramada { get; set; }

    // Datos bancarios guardados como referencia histórica
    public string NombreTitularDestino { get; set; } = "";
    public string BancoDestino { get; set; } = "";
    public string CLABEDestino { get; set; } = "";

    // Confirmación y registro del pago
    public DateTime? FechaPago { get; set; }
    public string ReferenciaTransferencia { get; set; } = "";
    public string ObservacionesAdministrativas { get; set; } = "";
}