namespace Web2_CRUD.Application.DTOs;

public record ClienteDto(int Id, string Nome, string Email);

public record CriarClienteDto(string Nome, string Email);

public record AtualizarClienteDto(string? Nome, string? Email);
