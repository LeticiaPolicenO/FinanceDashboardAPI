using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using FinanceDashboard.DTOs;
using FinanceDashboard.Models;
using FinanceDashboard.Repositories.Interfaces;
using FinanceDashboard.Models.Enums;


namespace FinanceDashboard.Services
{
    public class DashboardService
    {
        private readonly ILancamentoRepository _repository;

        public DashboardService(ILancamentoRepository repository)
        {
            _repository = repository;
        }

        // 🔹 Resumo financeiro (cards)
        public ResumoFinanceiroDTO ObterResumo()
        {
            var lancamentos = _repository.GetAll();

            var totalReceitas = lancamentos
                .Where(x => x.Tipo == TipoLancamento.Receita)
                .Sum(x => x.Valor);

            var totalDespesas = lancamentos
                .Where(x => x.Tipo == TipoLancamento.Despesa)
                .Sum(x => x.Valor);

            return new ResumoFinanceiroDTO
            {
                TotalReceitas = totalReceitas,
                TotalDespesas = totalDespesas,
                Saldo = totalReceitas - totalDespesas
            };
        }

        // 🔹 Gráfico Pizza – Gastos por categoria
        public IEnumerable<GastoPorCategoriaDTO> GastosPorCategoria()
        {
            return _repository.GetAll()
                .Where(x => x.Tipo == TipoLancamento.Despesa)
                .GroupBy(x => x.Categoria)
                .Select(g => new GastoPorCategoriaDTO
                {
                    Categoria = g.Key,
                    Total = g.Sum(x => x.Valor)
                })
                .ToList();
        }

        // 🔹 Gráfico Barra – Receitas x Despesas
        public ReceitaDespesaDTO ReceitasVsDespesas()
        {
            var dados = _repository.GetAll();

            return new ReceitaDespesaDTO
            {
                TotalReceitas = dados
                    .Where(x => x.Tipo == TipoLancamento.Receita)
                    .Sum(x => x.Valor),

                TotalDespesas = dados
                    .Where(x => x.Tipo == TipoLancamento.Despesa)
                    .Sum(x => x.Valor)
            };
        }

        // 🔹 Gráfico Linha – Evolução mensal do saldo
        public IEnumerable<EvolucaoMensalDTO> EvolucaoMensal()
        {
            var dados = _repository.GetAll()
                .OrderBy(x => x.Data)
                .ToList();

            return dados
                .GroupBy(x => new { x.Data.Year, x.Data.Month })
                .Select(g => new EvolucaoMensalDTO
                {
                    Mes = new DateTime(g.Key.Year, g.Key.Month, 1)
                        .ToString("MMM/yyyy", new CultureInfo("pt-BR")),

                    Saldo = g.Sum(x =>
                        x.Tipo == TipoLancamento.Receita ? x.Valor : -x.Valor)
                })
                .ToList();
        }
    }
}
