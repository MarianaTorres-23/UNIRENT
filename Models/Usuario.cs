namespace proyecto_renta.Models;

public class Usuario
{
    public int Id { get; set; }

    public string Nombre { get; set; } = "";

    public string Apellidos { get; set; } = "";

    public string Correo { get; set; } = "";

    public string Contrasena { get; set; } = "";

    public int UniversidadId { get; set; }

    public Universidad? Universidad { get; set; }

    // Tipo de cuenta dentro de UniRent
    public string Rol { get; set; } = "Usuario";

    // Indica si la cuenta continúa activa
    public bool Activa { get; set; } = true;
}