using GerenciadorDeVendas.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GerenciadorDeVendas.Infrastructure.Data
{
    public class PopulaBanco
    {
        private GerenciadorDeVendasContext _context;

        public PopulaBanco(GerenciadorDeVendasContext context)
        {
            _context = context;
        }

        public void Popular()
        {
            if (_context.Categorias.Any())
            {
                return;
            }

            var categorias = new List<Categoria>
            {
                new Categoria("Padaria"),
                new Categoria("Carnes"),
                new Categoria("Mercearia"),
                new Categoria("Matinais"),
                new Categoria("Frios e Laticínios"),
                new Categoria("Bebidas"),
                new Categoria("Utilidades Domésticas"),
                new Categoria("Limpeza"),
                new Categoria("Higiene"),
                new Categoria("Hortifruti"),
                new Categoria("PetShop")
            };

            _context.Categorias.AddRange(categorias);
            _context.SaveChanges();

            if (_context.Produto.Any())
            {
                return;
            }

            var rand = new Random();
            for (int i = 0; i < 1000; i++)
            {
                var categoriaAleatoria = categorias[rand.Next(categorias.Count)];
                _context.Produto.Add(new Produto(
                    "PRODUTO_" + i, 
                    rand.Next(1, 100), 
                    DateTime.SpecifyKind(new DateTime(rand.Next(2021, 2030), rand.Next(1, 12), rand.Next(1, 28)), DateTimeKind.Utc), 
                    categoriaAleatoria.Id
                ));
            }
            _context.SaveChanges();
        }
    }
}
