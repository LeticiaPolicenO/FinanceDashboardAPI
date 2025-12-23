using FinanceDashboard.Models.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace FinanceDashboard.DTOs
{
    public class LancamentoCreateDTO
    {
        [Required]
        public string Descricao { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Valor { get; set; }

        [Required]
        public DateTime Data { get; set; }

        [Required]
        [EnumDataType(typeof(TipoLancamento), ErrorMessage = "Tipo inválido. Use 1 (Receita) ou 2 (Despesa).")]
        public TipoLancamento Tipo { get; set; }

        [Required]
        [EnumDataType(typeof(CategoriaLancamento), ErrorMessage = "Categoria inválida.")]
        public CategoriaLancamento Categoria { get; set; }
    }
}
