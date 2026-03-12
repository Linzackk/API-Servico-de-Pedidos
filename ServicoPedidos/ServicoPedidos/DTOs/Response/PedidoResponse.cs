namespace ServicoPedidos.DTOs.Response
{
    public class PedidoResponse
    {
        public int Id { get; set; }
        public List<ItemPedidoResponse> Itens { get; set; } = new();

        public decimal ValorTotal { get; set; }
    }
}
