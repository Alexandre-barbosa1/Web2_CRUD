using Microsoft.AspNetCore.Mvc;
using Web2_CRUD.Application.DTOs;
using Web2_CRUD.Application.Services;

namespace Web2_CRUD.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly ClienteService _service;
    private readonly PedidoService _pedidoService;

    public ClientesController(ClienteService service, PedidoService pedidoService)
    {
        _service = service;
        _pedidoService = pedidoService;
    }

    [HttpPost]
    public async Task<ActionResult<ClienteDto>> Criar(CriarClienteDto dto)
    {
        var criado = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(BuscarPorId), new { id = criado.Id }, criado);
    }

    [HttpGet]
    public async Task<ActionResult<List<ClienteDto>>> Listar()
        => Ok(await _service.ListarTodosAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteDto>> BuscarPorId(int id)
        => Ok(await _service.BuscarPorIdAsync(id));

    [HttpGet("{id:int}/pedidos")]
    public async Task<ActionResult<List<PedidoDto>>> BuscarPedidos(int id)
        => Ok(await _pedidoService.BuscarPorClienteIdAsync(id));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ClienteDto>> Atualizar(int id, AtualizarClienteDto dto)
        => Ok(await _service.AtualizarAsync(id, dto));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id, [FromQuery] bool confirmarCascade = false)
    {
        await _service.ExcluirAsync(id, confirmarCascade);
        return NoContent();
    }
}
