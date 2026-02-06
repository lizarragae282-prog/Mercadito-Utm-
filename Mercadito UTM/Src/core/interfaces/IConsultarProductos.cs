using MercaditoUTM.Src.core.entities;
using System.Collections.Generic;

namespace MercaditoUTM.Src.core.interfaces
{
    public interface IConsultarProductos
    {
        List<Articulo> ObtenerTodos();
    }
}