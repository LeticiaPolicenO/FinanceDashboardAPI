using FinanceDashboard.Models.Enums;
using System;
using System.Globalization;

namespace FinanceDashboard.DTOs
{
    public class LancamentoUpdateDTO
    {
        public string Descricao { get; set; }
        public decimal Valor { get; set; }
        public DateTime Data { get; set; }
        public TipoLancamento Tipo { get; set; }
        public CategoriaLancamento Categoria { get; set; }
    }
}
