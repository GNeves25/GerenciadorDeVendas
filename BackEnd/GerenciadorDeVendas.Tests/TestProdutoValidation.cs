using Xunit;
using GerenciadorDeVendas.Domain.Validators;
using GerenciadorDeVendas.Domain.Entities;

namespace GerenciadorDeVendas.Tests
{
    public class TestProdutoValidation
    {
        [Fact]
        public void TestaValidaNome()
        {
            var validator = new ProdutoValidation();
            var produto = new Produto(); // Empty product

            var result = validator.Validate(produto);
            
            Assert.False(result.IsValid); // Should fail because name is empty
        }
    }
}
