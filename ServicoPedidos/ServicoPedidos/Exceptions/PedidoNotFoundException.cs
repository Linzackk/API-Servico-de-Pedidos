namespace ServicoPedidos.Exceptions
{
    public class PedidoNotFoundException  :  Exception
    {
        public PedidoNotFoundException() 
            : base("Pedido não encontrado.") { }
    }
}
