namespace proyecto_renta.Models;

public class Producto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = "";

    public string Descripcion { get; set; } = "";

    public decimal PrecioRenta { get; set; }

    public string Categoria { get; set; } = "";

    public string Icono { get; set; } = "";
    public string? Foto { get; set; }

    public int UniversidadId { get; set; }

    public Universidad? Universidad { get; set; }

    // Usuario que publicó el producto
    public int? UsuarioId { get; set; }

    public Usuario? Usuario { get; set; }

    public decimal ValorEstimado { get; set; }  
    public decimal DepositoSeguridad { get; set; }
    
}