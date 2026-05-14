using Veltra.Domain.Entities;

namespace Veltra.Domain.Interfaces;

public interface IServicoRepository
{
    Task<IEnumerable<Servico>> GetAllAsync();
    Task<Servico> GetByIdAsync(int id);
    Task AddAsync(Servico servico);
}