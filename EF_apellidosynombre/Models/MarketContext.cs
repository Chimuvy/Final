using System.Data.Entity;
using EF_apellidosynombre.Models;

namespace EF_apellidosynombre.Models
{
    public class MarketContext : DbContext
    {
        public MarketContext() : base("name=MarketContext")
        {
        }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Producto> Productos { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categoria>().ToTable("Categoria");
            modelBuilder.Entity<Proveedor>().ToTable("Proveedor");
            modelBuilder.Entity<Producto>().ToTable("Producto");
        }
    }
}
