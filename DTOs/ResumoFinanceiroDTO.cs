using System.Globalization;

namespace FinanceDashboard.DTOs
{
    public class ResumoFinanceiroDTO
    {
        public decimal TotalReceitas { get; set; }
        public string TotalReceitasFormatado =>
            TotalReceitas.ToString("C", new CultureInfo("pt-BR"));

        public decimal TotalDespesas { get; set; }
        public string TotalDespesasFormatado =>
            TotalDespesas.ToString("C", new CultureInfo("pt-BR"));
        public decimal Saldo { get; set; }
        public string SaldoFormatado =>
    Saldo.ToString("C", new CultureInfo("pt-BR"));


    }
}
