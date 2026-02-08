using Microsoft.EntityFrameworkCore;
using GerenciadorDeVendas.Infrastructure.Data;
using GerenciadorDeVendas.Domain.Entities;
using GerenciadorDeVendas.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GerenciadorDeVendas.Infrastructure.Repositories
{
    public class ProdutoRepository : BaseRepository, IProdutoRepository
    {
        public ProdutoRepository(GerenciadorDeVendasContext context): base(context)
        {

        }
        public async Task AddAsync(Produto produto)
        {
            await _context.Produto.AddAsync(produto);
        }

        public async Task<Produto> FindByIdAsync(int id)
        {
            return await _context.Produto.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Produto>> ListAsync()
        {
            return await _context.Produto.Include(p => p.Categoria).ToListAsync();
        }

        public bool ProdutoExists(int id)
        {
            return _context.Produto.Any(produto => produto.Id == id);
        }

        public void Remove(Produto produto)
        {
            _context.Produto.Remove(produto);
        }

        public void Update(Produto produto)
        {
            _context.Produto.Update(produto);
        }
    }
}
