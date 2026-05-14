[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoRepository _repository;

    public ProdutosController(IProdutoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Produto>>> Get() => Ok(await _repository.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<Produto>> Post(Produto produto)
    {
        await _repository.AddAsync(produto);
        return CreatedAtAction(nameof(Get), new { id = produto.Id }, produto);
    }

    [HttpPatch("{id}/estoque")]
    public async Task<IActionResult> PatchEstoque(int id, [FromBody] int novaQuantidade)
    {
        await _repository.UpdateEstoqueAsync(id, novaQuantidade);
        return NoContent();
    }
}