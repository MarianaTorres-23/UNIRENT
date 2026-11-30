namespace proyecto_renta.Models;

public class CuentaBancaria
{
    public int Id { get; set; }

    // Usuario propietario de la cuenta
    public int UsuarioId { get; set; }

    public Usuario? Usuario { get; set; }

    // Datos bancarios
    public string NombreTitular { get; set; } = "";

    public string Banco { get; set; } = "";

    public string CLABE { get; set; } = "";

    // Estado de la cuenta
    public string EstadoVerificacion { get; set; } = "Pendiente";

    // Fecha de registro
    public DateTime FechaRegistro { get; set; } = DateTime.Now;
}