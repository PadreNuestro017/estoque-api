namespace Veltra.Domain.Entities;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty; 
    public string Time { get; set; } = string.Empty;
    public string Tamanho { get; set; } = string.Empty; 
    public int QuantidadeEstoque { get; set; }
    public decimal Preco { get; set; }
    public string? ImagemUrl { get; set; }
    public DateTime DataAtualizacao { get; set; } = DateTime.UtcNow;
}