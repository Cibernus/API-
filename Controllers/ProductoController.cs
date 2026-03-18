using AbarrotesRS.BasedeDatos.Models;
using AbarrotesRS.DTO;
using AbarrotesRS.Models;
using AbarrotesRS.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AbarrotesRS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly IProductosService _service;

        public ProductoController(IProductosService service)
        {
            _service = service;
        }

        // GET: api/Producto
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var productos = await _service.GetAllAsync();

            // Validamos si la lista es nula o si no contiene elementos (tuplas)
            if (productos == null || !productos.Any())
            {
                // Devolvemos un 200 OK pero con un mensaje informativo
                return Ok(new { mensaje = "No se encontraron productos en la base de datos.", data = new List<ProductoEntity>() });
            }

            return Ok(productos);
        }

        // GET: api/Producto/PROD-001
        [HttpGet("ConsultarProducto{claveProducto}")] // Ruta actualizada
        public async Task<IActionResult> GetByClave(string claveProducto) // Parámetro actualizado
        {
            var producto = await _service.GetByClaveAsync(claveProducto);
            if (producto == null)
                return NotFound($"No existe el producto con clave {claveProducto}");

            return Ok(producto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] ProductoDTO dto, [FromForm] IFormFile? Imagen)
        {
            try
            {
                Console.WriteLine($"Imagen: {Imagen?.FileName}, Length: {Imagen?.Length}");



                if (Imagen == null || Imagen.Length == 0)
                {
                    return BadRequest(new { Mensaje = "Debes subir una imagen." });
                }

                var nuevoProducto = await _service.CreateAsync(dto, Imagen);

                return CreatedAtAction(nameof(GetByClave),
                    new { claveProducto = nuevoProducto.claveProducto }, nuevoProducto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }
        
       
        // PUT: api/Producto/PROD-001
        [HttpPut("actualizarProducto/{claveProducto}")] // Agregué una '/' para que la ruta sea más limpia
        public async Task<IActionResult> Update(string claveProducto, [FromForm] ProductoDTO dto, [FromForm] IFormFile? archivoImagen)
        {
            try
            {
                // Pasamos 'archivoImagen' (el nuevo nombre) al servicio
                var productoActualizado = await _service.UpdateAsync(claveProducto, dto, archivoImagen);
                return Ok(productoActualizado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        [HttpDelete("eliminarProducto{claveProducto}")] // Ruta actualizada para consistencia
        public async Task<IActionResult> Delete(string claveProducto) // Parámetro actualizado
        {
            try
            {
                await _service.DeleteAsync(claveProducto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}