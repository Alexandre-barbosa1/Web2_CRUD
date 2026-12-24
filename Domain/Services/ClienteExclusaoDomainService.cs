using Web2_CRUD.Domain.Exceptions;

namespace Web2_CRUD.Domain.Services;

// Regra de negócio de domínio: bloqueia a exclusão de um cliente quando o valor total
// de seus pedidos excede o limite configurado, ou quando possui pedidos e a exclusão
// em cascata não foi confirmada.
public class ClienteExclusaoDomainService
{
    public void ValidarExclusao(decimal valorTotalPedidos, decimal limiteValor, int qtdPedidos, bool confirmarCascade)
    {
        if (valorTotalPedidos > limiteValor)
        {
            throw new ConflictException(
                $"Não é possível excluir o cliente, pois o valor total dos pedidos ({valorTotalPedidos:C}) excede o limite permitido.");
        }

        if (qtdPedidos > 0 && !confirmarCascade)
        {
            throw new ConflictException(
                $"Cliente possui {qtdPedidos} pedido(s). Repita a exclusão com confirmarCascade=true para excluir o cliente e seus pedidos (cascade).");
        }
    }
}
