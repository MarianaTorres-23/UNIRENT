using Microsoft.EntityFrameworkCore;

namespace proyecto_renta.Models;

public class UniRentDbContext : DbContext
{
    public UniRentDbContext(DbContextOptions<UniRentDbContext> options)
        : base(options)
    {
    }

    public DbSet<Universidad> Universidades { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Producto> Productos { get; set; }
    public DbSet<Renta> Rentas { get; set; }
    public DbSet<CuentaBancaria> CuentasBancarias { get; set; }
    public DbSet<CuentaReceptora> CuentasReceptoras { get; set; }
    public DbSet<MensajeChat> MensajesChat { get; set; }
    public DbSet<PagoPropietario> PagosPropietarios { get; set; }
    public DbSet<DevolucionDeposito> DevolucionesDepositos { get; set; }
    public DbSet<IntentoDevolucion> IntentosDevoluciones { get; set; }

    // COMUNICACIÓN ADMINISTRATIVA
    public DbSet<ConversacionAdministrativa> ConversacionesAdministrativas { get; set; }
    public DbSet<MensajeAdministrativo> MensajesAdministrativos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // PRODUCTOS
        modelBuilder.Entity<Producto>()
            .Property(p => p.PrecioRenta).HasPrecision(10, 2);

        modelBuilder.Entity<Producto>()
            .Property(p => p.ValorEstimado).HasPrecision(10, 2);

        modelBuilder.Entity<Producto>()
            .Property(p => p.DepositoSeguridad).HasPrecision(10, 2);

        // RENTAS
        modelBuilder.Entity<Renta>()
            .Property(r => r.PrecioRenta).HasPrecision(10, 2);

        modelBuilder.Entity<Renta>()
            .Property(r => r.DepositoGarantia).HasPrecision(10, 2);

        modelBuilder.Entity<Renta>()
            .Property(r => r.Total).HasPrecision(10, 2);

        // PAGOS A PROPIETARIOS
        modelBuilder.Entity<PagoPropietario>()
            .Property(p => p.MontoRenta).HasPrecision(10, 2);

        modelBuilder.Entity<PagoPropietario>()
            .Property(p => p.ComisionUniRent).HasPrecision(10, 2);

        modelBuilder.Entity<PagoPropietario>()
            .Property(p => p.MontoPropietario).HasPrecision(10, 2);

        modelBuilder.Entity<PagoPropietario>()
            .Property(p => p.NombreTitularDestino).HasMaxLength(150);

        modelBuilder.Entity<PagoPropietario>()
            .Property(p => p.BancoDestino).HasMaxLength(100);

        modelBuilder.Entity<PagoPropietario>()
            .Property(p => p.CLABEDestino).HasMaxLength(18);

        modelBuilder.Entity<PagoPropietario>()
            .Property(p => p.ReferenciaTransferencia).HasMaxLength(150);

        modelBuilder.Entity<PagoPropietario>()
            .Property(p => p.ObservacionesAdministrativas).HasMaxLength(500);

        // DEVOLUCIONES DE DEPÓSITO
        modelBuilder.Entity<DevolucionDeposito>()
            .Property(d => d.MontoOriginal).HasPrecision(10, 2);

        modelBuilder.Entity<DevolucionDeposito>()
            .Property(d => d.MontoDevuelto).HasPrecision(10, 2);

        modelBuilder.Entity<DevolucionDeposito>()
            .Property(d => d.MontoRetenido).HasPrecision(10, 2);

        // INTENTOS DE DEVOLUCIÓN
        modelBuilder.Entity<IntentoDevolucion>()
            .HasOne(i => i.DevolucionDeposito)
            .WithMany()
            .HasForeignKey(i => i.DevolucionDepositoId)
            .OnDelete(DeleteBehavior.Restrict);

        // USUARIOS
        modelBuilder.Entity<Usuario>()
            .HasOne(u => u.Universidad)
            .WithMany()
            .HasForeignKey(u => u.UniversidadId)
            .OnDelete(DeleteBehavior.Restrict);

        // PRODUCTOS Y SUS RELACIONES
        modelBuilder.Entity<Producto>()
            .HasOne(p => p.Universidad)
            .WithMany()
            .HasForeignKey(p => p.UniversidadId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Producto>()
            .HasOne(p => p.Usuario)
            .WithMany()
            .HasForeignKey(p => p.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        // RENTAS Y SUS RELACIONES
        modelBuilder.Entity<Renta>()
            .HasOne(r => r.Usuario)
            .WithMany()
            .HasForeignKey(r => r.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Renta>()
            .HasOne(r => r.Producto)
            .WithMany()
            .HasForeignKey(r => r.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        // CUENTAS BANCARIAS
        modelBuilder.Entity<CuentaBancaria>()
            .HasOne(c => c.Usuario)
            .WithMany()
            .HasForeignKey(c => c.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CuentaBancaria>()
            .HasIndex(c => c.UsuarioId)
            .IsUnique();

        // MENSAJES DEL CHAT DE RENTAS
        modelBuilder.Entity<MensajeChat>()
            .HasOne(m => m.Renta)
            .WithMany()
            .HasForeignKey(m => m.RentaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MensajeChat>()
            .HasOne(m => m.Usuario)
            .WithMany()
            .HasForeignKey(m => m.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        // PAGOS A PROPIETARIOS Y SUS RELACIONES
        modelBuilder.Entity<PagoPropietario>()
            .HasOne(p => p.Renta)
            .WithMany()
            .HasForeignKey(p => p.RentaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PagoPropietario>()
            .HasOne(p => p.Usuario)
            .WithMany()
            .HasForeignKey(p => p.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PagoPropietario>()
            .HasIndex(p => p.RentaId)
            .IsUnique();

        // DEVOLUCIONES Y SUS RELACIONES
        modelBuilder.Entity<DevolucionDeposito>()
            .HasOne(d => d.Renta)
            .WithMany()
            .HasForeignKey(d => d.RentaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DevolucionDeposito>()
            .HasOne(d => d.Usuario)
            .WithMany()
            .HasForeignKey(d => d.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DevolucionDeposito>()
            .HasIndex(d => d.RentaId)
            .IsUnique();

        // CONVERSACIONES ADMINISTRATIVAS
        modelBuilder.Entity<ConversacionAdministrativa>()
            .HasOne(c => c.Propietario)
            .WithMany()
            .HasForeignKey(c => c.PropietarioId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ConversacionAdministrativa>()
            .HasIndex(c => c.PropietarioId)
            .IsUnique();

        // MENSAJES ADMINISTRATIVOS
        modelBuilder.Entity<MensajeAdministrativo>()
            .HasOne(m => m.ConversacionAdministrativa)
            .WithMany()
            .HasForeignKey(m => m.ConversacionAdministrativaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MensajeAdministrativo>()
            .HasOne(m => m.Usuario)
            .WithMany()
            .HasForeignKey(m => m.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}