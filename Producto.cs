/// <summary>Modelo de datos de un producto del inventario.</summary>
public class Producto
{
    public int Codigo { get; }              // No cambia después de crearse.
    public string Nombre { get; }
    public string Categoria { get; }
    public decimal Precio { get; }
    public int Cantidad { get; private set; } // Solo cambia con CambiarCantidad.

    public Producto(int codigo, string nombre, string categoria, decimal precio, int cantidad)
    {
        Codigo = codigo;
        Nombre = nombre;
        Categoria = categoria;
        Precio = precio;
        Cantidad = cantidad;
    }

    /// <summary>Cambia las existencias. Rechaza valores negativos.</summary>
    public bool CambiarCantidad(int nuevaCantidad)
    {
        if (nuevaCantidad < 0) return false;
        Cantidad = nuevaCantidad;
        return true;
    }

    /// <summary>Da formato de pesos colombianos: $2.500.000</summary>
    public static string FormatoPesos(decimal valor)
    {
        var formato = new System.Globalization.NumberFormatInfo
        {
            NumberGroupSeparator = ".",
            NumberDecimalSeparator = ","
        };
        // Muestra decimales solo cuando el valor los tiene.
        return "$" + valor.ToString("#,##0.##", formato);
    }

    public override string ToString()
    {
        return $"Código: {Codigo} | Nombre: {Nombre} | Categoría: {Categoria} | " +
               $"Precio: {FormatoPesos(Precio)} | Cantidad: {Cantidad}";
    }
}
