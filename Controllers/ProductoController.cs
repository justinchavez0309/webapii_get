using Microsoft.AspNetCore.Mvc;
using webapii.Models;
using webapii.Services;

namespace webapii.Controllers
//Creando las rutas
{//
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly ProductoService _productoService;
        private List<Producto> productos = new List<Producto>();

        public ProductoController( ProductoService productoService )
        {
            _productoService = productoService;
        }

        [HttpGet]
        public ActionResult<List<Producto>> Get()
        {
            return productos = _productoService.ObtenerTodos();
        }
    }
}//