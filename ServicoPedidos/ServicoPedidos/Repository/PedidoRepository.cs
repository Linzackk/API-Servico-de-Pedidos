using ServicoPedidos.Models;

namespace ServicoPedidos.Repository
{
    public class PedidoRepository : IPedidoRepository
    {
        private List<Pedido> pedidos = new();
        private static int ultimoId = 0;

        private int ObterIndexPedido(int id)
        {
            return pedidos.FindIndex(i => i.Id == id);
        }
        public void AdicionarPedido(Pedido pedido)
        {
            pedido.DefinirId(++ultimoId);
            pedidos.Add(pedido);
        }

        public Pedido? ObterPedidoPorId(int id)
        {
            int index = ObterIndexPedido(id);
            if (index == -1)
                return null;

            return pedidos[index];
        }

        public bool RemoverPedido(int id)
        {
            int index = ObterIndexPedido(id);
            if (index == -1)
                return false;

            pedidos.RemoveAt(index);
            return true;
        }

        public bool AtualizarPedido(Pedido pedidoAtualizado)
        {
            int index = ObterIndexPedido(pedidoAtualizado.Id);
            if (index == -1)
                return false;

            pedidos[index] = pedidoAtualizado;
            return true;
        }
    }
}
