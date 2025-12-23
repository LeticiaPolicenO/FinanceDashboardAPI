using FinanceDashboard.Models.Enums;
using System;
using System.Globalization;

namespace FinanceDashboard.DTOs
{
    public class LancamentoReadDTO
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public decimal Valor { get; set; }
        public string ValorFormatado =>
        Valor.ToString("C", new CultureInfo("pt-BR"));
        public DateTime Data { get; set; }
        public TipoLancamento Tipo { get; set; }
        public CategoriaLancamento Categoria { get; set; }
    }

}
