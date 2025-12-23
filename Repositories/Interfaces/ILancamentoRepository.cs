using System.Collections.Generic;
using FinanceDashboard.Models;

namespace FinanceDashboard.Repositories.Interfaces
{
    public interface ILancamentoRepository
    {
        void Add(Lancamento lancamento);
        IEnumerable<Lancamento> GetAll();
        Lancamento GetById(int id);
        void Update(Lancamento lancamento);
    }
}
