namespace ServicoPedidos.DTOs.Response
{
    public class ItemPedidoResponse
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
    }
}
