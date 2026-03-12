using ServicoPedidos.DTOs.Request;
using ServicoPedidos.DTOs.Response;
using ServicoPedidos.Exceptions;
using ServicoPedidos.Models;
using ServicoPedidos.Repository;
namespace ServicoPedidos.Services
{
    public class PedidoService : IPedidoService
    {
        private IPedidoRepository _repository;
        public PedidoService(IPedidoRepository repository)
        {
            _repository = repository;
        }
        public PedidoResponse CriarPedido(CriarPedidoRequest request)
        {
            if (request.Itens.Count() <= 0)
                throw new ArgumentException("Pedido não pode ser criado sem itens.");

            Pedido pedido = new Pedido();

            foreach (var itemDto in request.Itens)
            {
                ItemPedido item = new ItemPedido(
                    itemDto.Nome,
                    itemDto.Preco,
                    itemDto.Quantidade
                );
                pedido.AdicionarItem(item);
            }

            _repository.AdicionarPedido(pedido);

            PedidoResponse response = new PedidoResponse();

            var pedidoResponse = new PedidoResponse
            {
                Id = pedido.Id,
                ValorTotal = pedido.ValorTotal
            };

            foreach (var item in pedido.Itens)
            {
                pedidoResponse.Itens.Add(new ItemPedidoResponse
                {
                    Id = item.Id,
                    Nome = item.Nome,
                    Preco = item.Preco,
                    Quantidade = item.Quantidade
                });
            }
            return pedidoResponse;
        }

        public PedidoResponse ObterPedido(int id)
        {
            var pedidoRepository = _repository.ObterPedidoPorId(id);

            if (pedidoRepository == null)
                throw new PedidoNotFoundException();

            PedidoResponse pedidoResponse = new PedidoResponse();
            pedidoResponse.Id = pedidoRepository.Id;
            pedidoResponse.ValorTotal = pedidoRepository.ValorTotal;

            foreach (var item in pedidoRepository.Itens)
            {
                ItemPedidoResponse itemResponse = new ItemPedidoResponse();

                itemResponse.Id = item.Id;
                itemResponse.Nome = item.Nome;
                itemResponse.Preco = item.Preco;
                itemResponse.Quantidade = item.Quantidade;

                pedidoResponse.Itens.Add(itemResponse);
            }

            return pedidoResponse;
        }

        public void DeletarPedido(int id)
        {
            bool sucesso = _repository.RemoverPedido(id);
            if (!sucesso)
                throw new PedidoNotFoundException();
        }

        public void AtualizarPedido(CriarPedidoRequest novoPedido, int id)
        {
            Pedido pedidoAtualizado = new Pedido();
            pedidoAtualizado.DefinirId(id);

            foreach(var item in novoPedido.Itens)
            {
                ItemPedido itemAtualizado = new ItemPedido(
                    item.Nome,
                    item.Preco,
                    item.Quantidade
                );

                pedidoAtualizado.AdicionarItem(itemAtualizado);
            }

            _repository.AtualizarPedido(pedidoAtualizado);
        }
    }
}
