using FinanceDashboard.Models.Enums;
using System.Drawing;
using System.Globalization;

namespace FinanceDashboard.DTOs
{
    public class GastoPorCategoriaDTO
    {
        public CategoriaLancamento Categoria { get; set; }
        public decimal Total { get; set; }
        public string TotalFormatado =>
            Total.ToString("C", new CultureInfo("pt-BR"));

    }
}
