using Microsoft.EntityFrameworkCore;
using Veltra.Domain.Entities;

namespace Veltra.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Servico> Servicos { get; set; }
    
    public DbSet<Produto> Produtos { get; set; }
}