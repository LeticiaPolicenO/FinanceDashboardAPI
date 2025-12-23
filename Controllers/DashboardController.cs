using FinanceDashboard.DTOs;
using FinanceDashboard.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinanceDashboard.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly DashboardService _service;

        public DashboardController(DashboardService service)
        {
            _service = service;
        }

        // 🔹 Cards – Resumo financeiro
        [HttpGet("resumo")]
        public ActionResult<ResumoFinanceiroDTO> Resumo()
        {
            var resultado = _service.ObterResumo();
            return Ok(resultado);
        }

        // 🔹 Gráfico Pizza – Gastos por categoria
        [HttpGet("gastos-por-categoria")]
        public IActionResult GastosPorCategoria()
        {
            var resultado = _service.GastosPorCategoria();
            return Ok(resultado);
        }

        // 🔹 Gráfico Barra – Receitas x Despesas
        [HttpGet("receitas-vs-despesas")]
        public IActionResult ReceitasVsDespesas()
        {
            var resultado = _service.ReceitasVsDespesas();
            return Ok(resultado);
        }

        // 🔹 Gráfico Linha – Evolução mensal do saldo
        [HttpGet("evolucao-mensal")]
        public IActionResult EvolucaoMensal()
        {
            var resultado = _service.EvolucaoMensal();
            return Ok(resultado);
        }
    }
}
