using webapii.Models;
namespace webapii.Services
{
    public class ProductoService
    {
        private static List<Producto> _productos = new List<Producto>
        {
            new Producto { Id = 1, Nombre = "Laptop", Cantidad = 10, Estado = "Disponible" },
            new Producto { Id = 2, Nombre = "Smartphone", Cantidad = 0, Estado = "Agotado" },
            new Producto { Id = 3, Nombre = "Tablet", Cantidad = 5, Estado = "Disponible" }
        };

        // Obtener todos los datos
        public List<Producto> ObtenerTodos() => _productos;
    }
}