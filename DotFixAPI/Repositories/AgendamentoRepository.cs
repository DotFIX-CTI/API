using DotFixAPI.Contexts;
using DotFixAPI.Domains;
using DotFixAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DotFixAPI.Repositories
{
	public class AgendamentoRepository : IAgendamentoRepository
	{
		private readonly DotFixContext _context;

		public AgendamentoRepository(DotFixContext context)
		{
			_context = context;
		}

		public async Task<List<Agendamento>> ListarAsync(CancellationToken cancellationToken = default)
		{
			return await _context.Agendamento
				.Include(a => a.Equipe)
				.Include(a => a.StatusAgendamento)
				.OrderByDescending(a => a.DataAgendamento)
				.ToListAsync(cancellationToken);
		}

		public async Task<Agendamento?> ObterPorIdAsync(int id, CancellationToken cancellationToken = default)
		{
			return await _context.Agendamento
				.Include(a => a.Equipe)
				.Include(a => a.StatusAgendamento)
				.FirstOrDefaultAsync(a => a.AgendamentoID == id, cancellationToken);
		}

		public async Task AdicionarAsync(Agendamento agendamento, CancellationToken cancellationToken = default)
		{
			await _context.Agendamento.AddAsync(agendamento, cancellationToken);
			await _context.SaveChangesAsync(cancellationToken);
		}

		public async Task AtualizarAsync(Agendamento agendamento, CancellationToken cancellationToken = default)
		{
			_context.Agendamento.Update(agendamento);
			await _context.SaveChangesAsync(cancellationToken);
		}

		public async Task DeletarAsync(Agendamento agendamento, CancellationToken cancellationToken = default)
		{
			_context.Agendamento.Remove(agendamento);
			await _context.SaveChangesAsync(cancellationToken);
		}

		public async Task<List<Agendamento>> ObterPorPeriodoAsync(DateTime dataInicio, DateTime dataFim, CancellationToken cancellationToken = default)
		{
			return await _context.Agendamento
				.AsNoTracking()
				.Where(a => a.DataAgendamento >= dataInicio
						 && a.DataAgendamento <= dataFim
						 && a.StatusAgendamentoID != 4) // Ignora Cancelados
				.ToListAsync(cancellationToken);
		}

		public async Task<SedeDaEmpresa?> ObterSedeAsync(CancellationToken cancellationToken = default)
		{
			return await _context.SedeDaEmpresa
				.AsNoTracking()
				.FirstOrDefaultAsync(cancellationToken);
		}
	}
}