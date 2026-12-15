using Microsoft.EntityFrameworkCore;

public class AppUTNAPIContext(DbContextOptions<AppUTNAPIContext> options) : DbContext(options)
{
    public DbSet<AppUTN.Entidades.Cliente> Clientes { get; set; } = default!;
    public DbSet<AppUTN.Entidades.Factura> Facturas { get; set; } = default!;
    public DbSet<AppUTN.Entidades.FacturaDetalle> FacturaDetalles { get; set; } = default!;
    public DbSet<AppUTN.Entidades.Producto> Productos { get; set; } = default!;
    public DbSet<AppUTN.Entidades.Proveedor> Proveedores { get; set; } = default!;
}
