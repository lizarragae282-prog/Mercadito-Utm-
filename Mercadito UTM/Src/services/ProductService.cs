using MercaditoUTM.Src.core.entities;
using MercaditoUTM.Src.core.interfaces;
using System.Collections.Generic;

namespace MercaditoUTM.Src.services
{
    public class ProductService : IConsultarProductos
    {
        public List<Articulo> ObtenerTodos()
        {
            return new List<Articulo>
            {
                new Articulo { Nombre = "Laptop Gamer", Descripcion = "Laptop para juegos de alta gama", Marca = "ASUS", Modelo = "ROG Strix G15", SKU = "ROG-G513-R9", Precio = 25000.00m, Stock = 10 },
                new Articulo { Nombre = "Mouse Inalámbrico", Descripcion = "Mouse ergonómico inalámbrico", Marca = "Logitech", Modelo = "MX Master 3", SKU = "LOG-MXM3-GR", Precio = 1500.00m, Stock = 50 }
            };
        }
    }
}
