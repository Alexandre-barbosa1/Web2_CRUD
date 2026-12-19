namespace Web2_CRUD.Application.DTOs;

public record PedidoDto(int Id, string Produto, decimal Valor, int ClienteId, string? ClienteNome);

public record CriarPedidoDto(int ClienteId, string Produto, decimal Valor);

public record AtualizarPedidoDto(string? Produto, decimal? Valor, int? ClienteId);
