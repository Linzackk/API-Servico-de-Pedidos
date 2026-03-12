namespace ServicoPedidos.Models
{
    public class ItemPedido
    {
        public int Id { get; private set; }
        public string Nome { get; private set; }
        public decimal Preco { get; private set; }
        public int Quantidade { get; private set; }

        public ItemPedido(string nome, decimal preco, int quantidade)
        {
            Nome = nome;
            Preco = preco;
            Quantidade = quantidade;
        }

        public decimal CalcularValorTotal()
        {
            return Preco * Quantidade;
        }

        public void DefinirId(int id)
        {
            Id = id;
        }
    }
}
