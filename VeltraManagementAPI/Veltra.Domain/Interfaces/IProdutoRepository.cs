using Veltra.Domain.Entities;

namespace Veltra.Domain.Interfaces;

public interface IProdutoRepository
{
    Task<IEnumerable<Produto>> GetAllAsync();
    Task<Produto?> GetByIdAsync(int id);
    Task AddAsync(Produto produto);
    Task UpdateEstoqueAsync(int id, int novaQuantidade); 
}