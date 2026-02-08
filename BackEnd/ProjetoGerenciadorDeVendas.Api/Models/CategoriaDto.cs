
using System.Collections.Generic;

namespace ProjetoGerenciadorDeVendas.Api.Models
{
    public class CategoriaDto
    {
        public int Codigo { get; set; }
        public string Nome { get; set; }
        // public ICollection<ProdutoDto> Produtos { get; set; } // Avoid circular ref if needed, but entity has ICollection<Produto>
    }
}
