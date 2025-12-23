using FinanceDashboard.DTOs;
using FinanceDashboard.Models;
using FinanceDashboard.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace FinanceDashboard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LancamentosController : ControllerBase
    {
        private readonly ILancamentoRepository _repository;

        public LancamentosController(ILancamentoRepository repository)
        {
            _repository = repository;
        }

        // 🔹 GET: api/lancamentos
        [HttpGet]
        public ActionResult<IEnumerable<LancamentoReadDTO>> Listar()
        {
            var dados = _repository.GetAll();

            var resultado = dados.Select(MapToReadDTO).ToList();

            return Ok(resultado);
        }

        // 🔹 GET: api/lancamentos/{id}
        [HttpGet("{id}")]
        public ActionResult<LancamentoReadDTO> ObterPorId(int id)
        {
            var lancamento = _repository.GetById(id);
            if (lancamento == null)
                return NotFound();

            return Ok(MapToReadDTO(lancamento));
        }

        // 🔹 POST: api/lancamentos
        [HttpPost]
        public IActionResult Criar([FromBody] LancamentoCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var lancamento = new Lancamento
            {
                Descricao = dto.Descricao,
                Valor = dto.Valor,
                Data = dto.Data,
                Tipo = dto.Tipo,
                Categoria = dto.Categoria
            };

            _repository.Add(lancamento);

            var readDto = MapToReadDTO(lancamento);

            return CreatedAtAction(
                nameof(ObterPorId),
                new { id = readDto.Id },
                readDto
            );
        }

        // 🔹 PUT: api/lancamentos/{id}
        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, [FromBody] LancamentoUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var lancamento = _repository.GetById(id);
            if (lancamento == null)
                return NotFound();

            lancamento.Descricao = dto.Descricao;
            lancamento.Valor = dto.Valor;
            lancamento.Data = dto.Data;
            lancamento.Tipo = dto.Tipo;
            lancamento.Categoria = dto.Categoria;

            _repository.Update(lancamento);

            return NoContent();
        }


        // ==============================
        // 🔧 MÉTODO PRIVADO DE MAPEAMENTO
        // ==============================
        private static LancamentoReadDTO MapToReadDTO(Lancamento x)
        {
            return new LancamentoReadDTO
            {
                Id = x.Id,
                Descricao = x.Descricao,
                Valor = x.Valor,
                Data = x.Data,
                Tipo = x.Tipo,
                Categoria = x.Categoria
            };
        }
    }
}
