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
    }
}
