using System.ComponentModel.DataAnnotations;

namespace proyecto_renta.Models;

public class MensajeAdministrativo
{
    public int Id { get; set; }

    public int ConversacionAdministrativaId { get; set; }

    public ConversacionAdministrativa? ConversacionAdministrativa { get; set; }

    public int UsuarioId { get; set; }

    public Usuario? Usuario { get; set; }

    [Required]
    [StringLength(1000)]
    public string Mensaje { get; set; } = string.Empty;

    public DateTime FechaEnvio { get; set; } = DateTime.Now;

    public bool Leido { get; set; } = false;
}