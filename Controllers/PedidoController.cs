using Microsoft.AspNetCore.Mvc;
using AbarrotesRS.DTO;
using AbarrotesRS.Models;
using AbarrotesRS.Services.Interface;

namespace AbarrotesRS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;

        public PedidoController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        // GET: api/pedido
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var pedidos = await _pedidoService.GetAllAsync();

            if (pedidos == null || !pedidos.Any())
            {
                
                return NotFound("No se encontraron pedidos en el sistema.");
                
            }

            return Ok(pedidos);
        }

        // GET: api/pedido/{clave}
        [HttpGet("ConsultarPedido{clavePedido}")]
        public async Task<IActionResult> GetById(string clave)
        {
            var pedido = await _pedidoService.GetByIdAsync(clave);
            if (pedido == null)
                return NotFound($"No se encontró el pedido con clave {clave}");

            return Ok(pedido);
        }

        // POST: api/pedido
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PedidoDTO pedido)
        {
            var entity = await _pedidoService.CreateAsync(pedido);
            return CreatedAtAction(nameof(GetById), new { clave = entity.ClavePedido }, entity);
        }

        // PUT: api/pedido/{clave}
        [HttpPut("actualizarPedido{clavePedido}")]
        public async Task<IActionResult> Update(string clave, [FromBody] PedidoDTO pedido)
        {
            await _pedidoService.UpdateAsync(clave, pedido);
            return NoContent(); // Solo confirmación, sin retornar entidad
        }

        // DELETE: api/pedido/{clave}
        [HttpDelete("eliminarPedido{clavePedido}")]
        public async Task<IActionResult> Delete(string clave)
        {
            await _pedidoService.DeleteAsync(clave);
            return NoContent(); // Solo confirmación, sin retornar entidad
        }
    }
}
