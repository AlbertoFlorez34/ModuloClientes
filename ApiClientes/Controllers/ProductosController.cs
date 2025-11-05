using ApiClientes.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiClientes.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        // Lista simulada en memoria
        private static List<Producto> productos = new List<Producto>();

        // GET api/productos
        [HttpGet]
        public ActionResult<IEnumerable<Producto>> GetProductos()
        {
            return Ok(productos);
        }

        // GET api/productos/1
        [HttpGet("{id}")]
        public ActionResult<Producto> GetProducto(int id)
        {
            var producto = productos.FirstOrDefault(p => p.Id == id);
            if (producto == null)
                return NotFound();

            return Ok(producto);
        }

        // POST api/productos
        [HttpPost]
        public ActionResult<Producto> CrearProducto([FromBody] Producto nuevo)
        {
            nuevo.Id = productos.Count + 1;
            productos.Add(nuevo);
            return CreatedAtAction(nameof(GetProducto), new { id = nuevo.Id }, nuevo);
        }

        // PUT api/productos/1
        [HttpPut("{id}")]
        public IActionResult ActualizarProducto(int id, [FromBody] Producto actualizado)
        {
            var producto = productos.FirstOrDefault(p => p.Id == id);
            if (producto == null)
                return NotFound();

            producto.Nombre = actualizado.Nombre;
            producto.Precio = actualizado.Precio;
            producto.Stock = actualizado.Stock;
            return NoContent();
        }

        // DELETE api/productos/1
        [HttpDelete("{id}")]
        public IActionResult EliminarProducto(int id)
        {
            var producto = productos.FirstOrDefault(p => p.Id == id);
            if (producto == null)
                return NotFound();

            productos.Remove(producto);
            return NoContent();
        }
    }
}