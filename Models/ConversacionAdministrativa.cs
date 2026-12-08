using System.ComponentModel.DataAnnotations;

namespace proyecto_renta.Models;

public class ConversacionAdministrativa
{
    public int Id { get; set; }

    public int PropietarioId { get; set; }

    public Usuario? Propietario { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public DateTime? FechaUltimoMensaje { get; set; }

    public bool Activa { get; set; } = true;
}