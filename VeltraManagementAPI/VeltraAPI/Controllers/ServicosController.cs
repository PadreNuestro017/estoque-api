using Microsoft.AspNetCore.Mvc;
using Veltra.Domain.Entities;
using Veltra.Domain.Interfaces;

namespace VeltraAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicosController : ControllerBase
{
    private readonly IServicoRepository _repository;

    public ServicosController(IServicoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Servico>>> Get() 
    {
        var servicos = await _repository.GetAllAsync();
        return Ok(servicos);
    }

    [HttpPost]
    public async Task<ActionResult<Servico>> Post(Servico servico)
    {
        await _repository.AddAsync(servico);
        return CreatedAtAction(nameof(Get), new { id = servico.Id }, servico);
    }
}