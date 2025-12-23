using System.Drawing;
using System.Globalization;

namespace FinanceDashboard.DTOs
{
    public class ReceitaDespesaDTO
    {
        public decimal TotalReceitas { get; set; }
        public string TotalReceitasFormatado =>
            TotalReceitas.ToString("C", new CultureInfo("pt-BR"));
        public decimal TotalDespesas { get; set; }
        public string TotalDespesasFormatado =>
            TotalDespesas.ToString("C", new CultureInfo("pt-BR"));
    }
}
