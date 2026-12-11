/// <summary>Nodo de la lista: guarda un producto y la referencia al siguiente nodo.</summary>
public class NodoProducto
{
    public Producto Dato { get; }
    public NodoProducto? Siguiente { get; set; } // null si es el último.

    public NodoProducto(Producto producto)
    {
        Dato = producto;
        Siguiente = null;
    }
}
