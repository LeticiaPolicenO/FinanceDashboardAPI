using FinanceDashboard.Models.Enums;
using Microsoft.Extensions.Options;
using System;
using System.Globalization;

namespace FinanceDashboard.Models
{
    public class Lancamento
    {
        public int Id { get; set; }

        public string Descricao { get; set; }
        public decimal Valor {  get; set; }
        public DateTime Data { get; set; }
        public TipoLancamento Tipo { get; set; }
        public CategoriaLancamento Categoria { get; set; }
    }

}
