namespace ServicoPedidos.Models
{
    public class Pedido
    {
        public int Id { get; private set; }

        private List<ItemPedido> itens = new();
        public IReadOnlyList<ItemPedido> Itens { get => itens; }
        public decimal ValorTotal { get; private set; }
        public void AdicionarItem(ItemPedido item)
        {
            itens.Add(item);
            CalcularTotal();
        }

        private void CalcularTotal()
        {
            ValorTotal = itens.Sum(item => item.CalcularValorTotal());
        }

        public void DefinirId(int id)
        {
            Id = id;
        }
    }
}
