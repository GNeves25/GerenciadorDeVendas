using GerenciadorDeVendas.Application.Interfaces;
using GerenciadorDeVendas.Domain.Entities;
using GerenciadorDeVendas.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GerenciadorDeVendas.Application.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<IEnumerable<Categoria>> GetAllAsync()
        {
            return await _categoriaRepository.GetAllAsync();
        }

        public async Task<Categoria> GetByIdAsync(int id)
        {
            return await _categoriaRepository.GetByIdAsync(id);
        }

        public async Task<Categoria> CreateAsync(Categoria categoria)
        {
            return await _categoriaRepository.CreateAsync(categoria);
        }

        public async Task<Categoria> UpdateAsync(Categoria categoria)
        {
            return await _categoriaRepository.UpdateAsync(categoria);
        }

        public async Task<Categoria> DeleteAsync(int id)
        {
            return await _categoriaRepository.DeleteAsync(id);
        }
    }
}
