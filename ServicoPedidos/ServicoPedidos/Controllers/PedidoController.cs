using Microsoft.AspNetCore.Mvc;
using ServicoPedidos.DTOs.Request;
using ServicoPedidos.Services;

namespace ServicoPedidos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoController : Controller
    {
        private IPedidoService _service;
        public PedidoController(IPedidoService service)
        {
            _service = service;
        }
        [HttpPost]
        public IActionResult CriarPedido([FromBody] CriarPedidoRequest novoPedido)
        {
            var pedidoCriado = _service.CriarPedido(novoPedido);
            return CreatedAtAction(nameof(BuscarPedidoPorId), new { id = pedidoCriado.Id }, pedidoCriado);
        }

        [HttpGet("{id}")]
        public IActionResult BuscarPedidoPorId(int id)
        {
            var pedido = _service.ObterPedido(id);
            return Ok(pedido);
        }

        [HttpPut("{id}")]
        public IActionResult AtualizarPedido([FromBody] CriarPedidoRequest pedidoAtualizado, int id)
        {
            _service.AtualizarPedido(pedidoAtualizado, id);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult DeletarPedido(int id)
        {
            _service.DeletarPedido(id);
            return NoContent();
        }
    }
}
