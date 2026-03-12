using ServicoPedidos.Models;

namespace ServicoPedidos.Repository
{
    public interface IPedidoRepository
    {
        void AdicionarPedido(Pedido pedido);
        Pedido? ObterPedidoPorId(int id);
        bool RemoverPedido(int id);
        bool AtualizarPedido(Pedido pedidoAtualizado);
    }
}
