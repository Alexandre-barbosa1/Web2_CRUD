using Microsoft.AspNetCore.Mvc;
using Web2_CRUD.Application.DTOs;
using Web2_CRUD.Application.Services;

namespace Web2_CRUD.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly PedidoService _service;

    public PedidosController(PedidoService service) => _service = service;

    [HttpPost]
    public async Task<ActionResult<PedidoDto>> Criar(CriarPedidoDto dto)
    {
        var criado = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(BuscarPorId), new { id = criado.Id }, criado);
    }

    [HttpGet]
    public async Task<ActionResult<List<PedidoDto>>> Listar()
        => Ok(await _service.ListarTodosAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PedidoDto>> BuscarPorId(int id)
        => Ok(await _service.BuscarPorIdAsync(id));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PedidoDto>> Atualizar(int id, AtualizarPedidoDto dto)
        => Ok(await _service.AtualizarAsync(id, dto));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await _service.ExcluirAsync(id);
        return NoContent();
    }
}
