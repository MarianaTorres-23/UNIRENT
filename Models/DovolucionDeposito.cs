namespace proyecto_renta.Models;

public class DevolucionDeposito
{
    public int Id { get; set; }

    // Renta relacionada con la devolución
    public int RentaId { get; set; }
    public Renta? Renta { get; set; }

    // Estudiante que recibirá la devolución
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    // Desglose del depósito
    public decimal MontoOriginal { get; set; }
    public decimal MontoDevuelto { get; set; }
    public decimal MontoRetenido { get; set; }

    public string MotivoRetencion { get; set; } = "";

    // Estado del proceso de devolución
    public string Estado { get; set; } = "Pendiente de devolución";

    // Confirmación del estudiante
    public string EstadoConfirmacionEstudiante { get; set; } = "Pendiente";

    public DateTime? FechaConfirmacionEstudiante { get; set; }

    public string ObservacionesEstudiante { get; set; } = "";

    // Fechas y referencia
    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public DateTime? FechaDevolucion { get; set; }

    public string ReferenciaDevolucion { get; set; } = "";
}