namespace MercaditoUTM.Src.core.entities
{
    public record Articulo
    (
        string Nombre = "",
        string Descripcion = "",
        string Marca = "",
        string Modelo = "",
        string SKU = "",
        decimal Precio = 0m,
        int Stock = 0
    );
}