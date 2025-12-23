using System.Collections.Generic;
using System.Linq;
using FinanceDashboard.Data;
using FinanceDashboard.Models;
using FinanceDashboard.Repositories.Interfaces;

namespace FinanceDashboard.Repositories.Implementations
{
    public class LancamentoRepository : ILancamentoRepository
    {
        private readonly AppDbContext _context;

        public LancamentoRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Add(Lancamento lancamento)
        {
            _context.Lancamentos.Add(lancamento);
            _context.SaveChanges();
        }

        public IEnumerable<Lancamento> GetAll()
        {
            return _context.Lancamentos.ToList();
        }
        public Lancamento GetById(int id)
        {
            return _context.Lancamentos.FirstOrDefault(x => x.Id == id);
        }

        public void Update(Lancamento lancamento)
        {
            _context.Lancamentos.Update(lancamento);
            _context.SaveChanges();
        }

    }
}
