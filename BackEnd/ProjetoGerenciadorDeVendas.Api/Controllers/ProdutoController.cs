using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GerenciadorDeVendas.Infrastructure.Data;
using GerenciadorDeVendas.Domain.Entities;
using GerenciadorDeVendas.Application.Services;
using GerenciadorDeVendas.Application.Interfaces;
using ProjetoGerenciadorDeVendas.Api.Models;

namespace ProjetoGerenciadorDeVendas.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoService _produtoService;

        public ProdutoController(IProdutoService produtoService)
        {
            _produtoService = produtoService;
        }

        [HttpGet]
        public async Task<IEnumerable<ProdutoDto>> GetAllProdutosAsync()
        {
            var produtos = await _produtoService.ListAsync();
            return produtos.Select(p => new ProdutoDto
            {
                Codigo = p.Id,
                Nome = p.Nome,
                Quantidade = p.Quantidade,
                DataDeVencimento = p.DataDeVencimento,
                CategoriaId = p.CategoriaId,
                Categoria = p.Categoria != null ? new CategoriaDto { Codigo = p.Categoria.Id, Nome = p.Categoria.Nome } : null
            });
        }
        
        [HttpGet("{id}")]        
        public async Task<ActionResult<ProdutoDto>> GetProduto(int id)
        {
            var produto = await _produtoService.FindByIdAsync(id);

            if (produto == null)
            {
                return NotFound();
            }

            return new ProdutoDto
            {
                Codigo = produto.Id,
                Nome = produto.Nome,
                Quantidade = produto.Quantidade,
                DataDeVencimento = produto.DataDeVencimento,
                CategoriaId = produto.CategoriaId,
                Categoria = produto.Categoria != null ? new CategoriaDto { Codigo = produto.Categoria.Id, Nome = produto.Categoria.Nome } : null
            };
        }

        [HttpPut("{id}")]
        public IActionResult PutProduto(int id, ProdutoDto produtoDto)
        {
            if (id != produtoDto.Codigo)
            {
                return BadRequest();
            }

            var produto = new Produto
            {
                Id = produtoDto.Codigo,
                Nome = produtoDto.Nome,
                Quantidade = produtoDto.Quantidade,
                DataDeVencimento = produtoDto.DataDeVencimento,
                CategoriaId = produtoDto.CategoriaId
            };

            try
            {
                _produtoService.Update(produto);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (_produtoService.ProdutoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<ProdutoDto>> PostProduto(ProdutoDto produtoDto)
        {
            var produto = new Produto
            {
                Nome = produtoDto.Nome,
                Quantidade = produtoDto.Quantidade,
                DataDeVencimento = produtoDto.DataDeVencimento,
                CategoriaId = produtoDto.CategoriaId
            };

            await _produtoService.AddAsync(produto);

            produtoDto.Codigo = produto.Id;

            return CreatedAtAction("GetProduto", new { id = produto.Id }, produtoDto);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ProdutoDto>> DeleteProduto(int id)
        {
            var produto = await _produtoService.FindByIdAsync(id);
            if (produto == null)
            {
                return NotFound();
            }

            _produtoService.Remove(produto);

            return Ok();

        }
    }
}
