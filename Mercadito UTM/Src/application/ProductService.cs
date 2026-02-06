using MercaditoUTM.Src.core.entities;
using MercaditoUTM.Src.core.interfaces;
using System.Collections.Generic;
using System.Linq;

namespace MercaditoUTM.Src.application
{
    public class ProductService : IConsultarProductos
    {
        private readonly List<Articulo> _articulos;

        public ProductService()
        {
            _articulos = new List<Articulo>
            {
                new Articulo("Laptop Acer", "Laptop para trabajo y estudio", "Acer", "Aspire 5", "A515-56-547T", 12000.00m, 20),
                new Articulo("Mouse Gamer", "Mouse óptico con RGB", "Logitech", "G203", "910-005790", 800.00m, 40)
            };
        }

        public List<Articulo> ObtenerTodos()
        {
            try
            {
                // Simulate a potential error by uncommenting the line below
                // throw new Exception("Simulated error while loading products.");
                return _articulos.OrderByDescending(a => a.Precio).ToList();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error al cargar la lista de productos: {ex.Message}");
                Console.ResetColor();
                return new List<Articulo>(); // Return an empty list in case of error
            }
        }
    }
}
