namespace proyecto_renta.Models;

public class Renta
{
    public int Id { get; set; }

    // Usuario que solicita la renta
    public int UsuarioId { get; set; }

    public Usuario? Usuario { get; set; }

    // Producto que quiere rentar
    public int ProductoId { get; set; }

    public Producto? Producto { get; set; }

    // Periodo de la renta
    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    // Días calculados de la renta
    public int Dias { get; set; }

    // Precio de la renta
    public decimal PrecioRenta { get; set; }

    // Depósito de garantía
    public decimal DepositoGarantia { get; set; }

    // Total de renta + depósito
    public decimal Total { get; set; }

    // Estado general de la solicitud
    public string Estado { get; set; } = "Pendiente de revisión";

    // Información de cancelación
    public DateTime? FechaCancelacion { get; set; }

    public decimal ReembolsoRenta { get; set; }

    public decimal ReembolsoDeposito { get; set; }

    public string MotivoCancelacion { get; set; } = "";

    // Información del pago
    public string MetodoPago { get; set; } = "";

    public string EstadoPago { get; set; } = "Pendiente";

    public DateTime? FechaPago { get; set; }

    public string ComprobantePago { get; set; } = "";

    public string ReferenciaPago { get; set; } = "";

    // Información de entrega del producto
    public string EstadoEntrega { get; set; } = "Pendiente";

    public DateTime? FechaEntregaReal { get; set; }

    // Información de devolución del producto
    public string EstadoDevolucion { get; set; } = "Pendiente";

    public DateTime? FechaDevolucionReal { get; set; }

    public string ObservacionesDevolucion { get; set; } = "";

    // Información de devolución del depósito
    public string EstadoDeposito { get; set; } = "Pendiente de revisión";

    public decimal MontoDevueltoDeposito { get; set; }

    public decimal MontoRetenidoDeposito { get; set; }

    public DateTime? FechaRevisionDeposito { get; set; }
}