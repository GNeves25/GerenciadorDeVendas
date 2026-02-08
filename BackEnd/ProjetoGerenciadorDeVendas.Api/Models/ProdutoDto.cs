
namespace ProjetoGerenciadorDeVendas.Api.Models
{
    public class ProdutoDto
    {
        public int Codigo { get; set; }
        public string Nome { get; set; }
        public int Quantidade { get; set; }
        public DateTime DataDeVencimento { get; set; }
        public int CategoriaId { get; set; }
        public CategoriaDto Categoria { get; set; }
    }
}
