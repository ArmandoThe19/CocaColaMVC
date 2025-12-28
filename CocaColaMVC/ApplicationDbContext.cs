using Microsoft.EntityFrameworkCore;
using CocaColaMVC.Models;
using CocaColaMVC.DWH;

namespace CocaColaMVC
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Canal> Canales { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetalleVentas { get; set; }


        // DATA WAREHOUSE (CocaCola_DWH)
        public DbSet<DimTiempo> DimTiempos { get; set; }
        public DbSet<DimProducto> DimProductos { get; set; }
        public DbSet<DimCliente> DimClientes { get; set; }
        public DbSet<DimCanal> DimCanales { get; set; }
        public DbSet<FactVenta> FactVentas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Categoria>().ToTable("Categorias");
            modelBuilder.Entity<Producto>().ToTable("Productos");
            modelBuilder.Entity<Canal>().ToTable("Canales");
            modelBuilder.Entity<Cliente>().ToTable("Clientes");
            modelBuilder.Entity<Venta>().ToTable("Ventas");
            modelBuilder.Entity<DetalleVenta>().ToTable("DetalleVentas");


            modelBuilder.Entity<DimTiempo>().ToTable("DimTiempo");
            modelBuilder.Entity<DimProducto>().ToTable("DimProducto");
            modelBuilder.Entity<DimCliente>().ToTable("DimCliente");
            modelBuilder.Entity<DimCanal>().ToTable("DimCanal");
            modelBuilder.Entity<FactVenta>().ToTable("Fact_Ventas");


            modelBuilder.Entity<FactVenta>().HasKey(f => f.IdHecho);
        }
    }
}