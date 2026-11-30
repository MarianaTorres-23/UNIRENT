namespace proyecto_renta.Models;

public class CuentaReceptora
{
    public int Id { get; set; }

    public string NombreTitular { get; set; } = "";

    public string Banco { get; set; } = "";

    public string CLABE { get; set; } = "";

    public string Concepto { get; set; } = "Pago de renta UniRent";

    public bool Activa { get; set; } = true;

    public DateTime FechaRegistro { get; set; } = DateTime.Now;
}