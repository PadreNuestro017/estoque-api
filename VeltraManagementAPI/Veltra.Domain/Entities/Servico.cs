namespace Veltra.Domain.Entities;

public class Servico
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public decimal Preco { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}