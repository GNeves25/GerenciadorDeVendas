using GerenciadorDeVendas.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GerenciadorDeVendas.Infrastructure.Data.Context.Configurations
{
    public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
    {
        public void Configure(EntityTypeBuilder<Categoria> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Nome)
                .HasMaxLength(50)
                .IsRequired();

            // Seed initial categories to avoid breaking the app immediately
            // Ideally this is done in a separate seeder, but for simplicity:
            /* 
            builder.HasData(
                new Categoria("Padaria"),
                new Categoria("Carnes"),
                new Categoria("Mercearia")
                // ... others
            );
            */
        }
    }
}
