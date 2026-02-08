using FluentValidation;
using GerenciadorDeVendas.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GerenciadorDeVendas.Domain.Validators
{
    public class ProdutoValidation : AbstractValidator<Produto>
    {
        public ProdutoValidation()
        {
            RuleFor(produto => produto.Nome).NotEmpty();
            RuleFor(produto => produto.Quantidade).NotEmpty();
            RuleFor(produto => produto.DataDeVencimento).NotEmpty();
            RuleFor(produto => produto.Categoria).NotEmpty();
        }
    }
}
