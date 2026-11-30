using proyecto_renta.Models;

namespace proyecto_renta;

public class UsuarioActualService
{
    public Usuario? UsuarioActual { get; private set; }

    public bool EstaLogueado =>
        UsuarioActual != null;

    public event Action? CambioSesion;

    public void IniciarSesion(Usuario usuario)
    {
        UsuarioActual = usuario;

        CambioSesion?.Invoke();
    }

    public void CerrarSesion()
    {
        UsuarioActual = null;

        CambioSesion?.Invoke();
    }
}