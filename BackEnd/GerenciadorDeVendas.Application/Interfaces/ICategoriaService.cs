using GerenciadorDeVendas.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GerenciadorDeVendas.Application.Interfaces
{
    public interface ICategoriaService
    {
        Task<IEnumerable<Categoria>> GetAllAsync();
        Task<Categoria> GetByIdAsync(int id);
        Task<Categoria> CreateAsync(Categoria categoria);
        Task<Categoria> UpdateAsync(Categoria categoria);
        Task<Categoria> DeleteAsync(int id);
    }
}
