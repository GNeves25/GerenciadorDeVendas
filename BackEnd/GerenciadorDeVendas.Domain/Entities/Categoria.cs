using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace GerenciadorDeVendas.Domain.Entities
{
    [Table("CATEGORIA")]
    public class Categoria : BaseClass
    {
        [Column("NOME")]
        public string Nome { get; set; }

        public Categoria() {}

        public Categoria(string nome)
        {
            Nome = nome;
        }
    }
}
