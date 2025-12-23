using System.Drawing;
using System.Globalization;

namespace FinanceDashboard.DTOs
{
    public class EvolucaoMensalDTO
    {
        public string Mes { get; set; }
        public decimal Saldo { get; set; }
        public string SaldoFormatado =>
            Saldo.ToString("C", new CultureInfo("pt-BR"));

    }
}
