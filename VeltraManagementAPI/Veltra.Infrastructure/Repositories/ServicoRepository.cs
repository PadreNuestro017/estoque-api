using Microsoft.EntityFrameworkCore;
using Veltra.Domain.Entities;
using Veltra.Domain.Interfaces;
using Veltra.Infrastructure.Data;

namespace Veltra.Infrastructure.Repositories;

public class ServicoRepository : IServicoRepository
{
    private readonly AppDbContext _context;

    public ServicoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Servico>> GetAllAsync() => await _context.Servicos.ToListAsync();

    public async Task<Servico> GetByIdAsync(int id) => await _context.Servicos.FindAsync(id) ?? throw new KeyNotFoundException($"Servico with id {id} not found");

    public async Task AddAsync(Servico servico)
    {
        await _context.Servicos.AddAsync(servico);
        await _context.SaveChangesAsync();
    }
}