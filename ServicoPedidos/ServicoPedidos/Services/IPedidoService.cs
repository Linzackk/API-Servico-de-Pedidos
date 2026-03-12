using ServicoPedidos.DTOs.Request;
using ServicoPedidos.DTOs.Response;

namespace ServicoPedidos.Services
{
    public interface IPedidoService
    {
        PedidoResponse CriarPedido(CriarPedidoRequest request);
        PedidoResponse ObterPedido(int id);
        void DeletarPedido(int id);
        void AtualizarPedido(CriarPedidoRequest novoPedido, int id);
    }
}
