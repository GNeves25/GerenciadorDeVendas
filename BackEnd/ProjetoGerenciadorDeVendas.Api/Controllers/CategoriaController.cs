using GerenciadorDeVendas.Application.Interfaces;
using GerenciadorDeVendas.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using ProjetoGerenciadorDeVendas.Api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjetoGerenciadorDeVendas.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriaController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaDto>>> GetAll()
        {
            var categorias = await _categoriaService.GetAllAsync();
            return Ok(categorias.Select(c => new CategoriaDto { Codigo = c.Id, Nome = c.Nome }));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaDto>> GetById(int id)
        {
            var categoria = await _categoriaService.GetByIdAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }
            return Ok(new CategoriaDto { Codigo = categoria.Id, Nome = categoria.Nome });
        }

        [HttpPost]
        public async Task<ActionResult<CategoriaDto>> Create(CategoriaDto categoriaDto)
        {
            var categoria = new Categoria { Nome = categoriaDto.Nome };
            var novaCategoria = await _categoriaService.CreateAsync(categoria);
            
            categoriaDto.Codigo = novaCategoria.Id;
            
            return CreatedAtAction(nameof(GetById), new { id = novaCategoria.Id }, categoriaDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, CategoriaDto categoriaDto)
        {
            if (id != categoriaDto.Codigo)
            {
                return BadRequest();
            }
            
            var categoria = new Categoria { Id = categoriaDto.Codigo, Nome = categoriaDto.Nome };
            await _categoriaService.UpdateAsync(categoria);
            
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var categoria = await _categoriaService.DeleteAsync(id);
            if (categoria == null)
            {
                return NotFound();
            }
            return Ok();
        }
    }
}
