using Microsoft.EntityFrameworkCore;
using GerenciadorDeVendas.Domain.Entities;

namespace GerenciadorDeVendas.Infrastructure.Data
{
    public class GerenciadorDeVendasContext : DbContext
    {
        public GerenciadorDeVendasContext(DbContextOptions<GerenciadorDeVendasContext> options)
            : base(options)
        {
        }

        public DbSet<Produto> Produto { get; set; }
        public DbSet<Categoria> Categorias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GerenciadorDeVendasContext).Assembly);
        }
    }
}
