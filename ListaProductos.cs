using System;

/// <summary>Lista simplemente enlazada propia para administrar el inventario.</summary>
public class ListaProductos
{
    private NodoProducto? cabeza; // Primer nodo. null = lista vacía.

    /// <summary>Indica si el inventario no tiene productos.</summary>
    public bool EstaVacia()
    {
        return cabeza == null;
    }

    /// <summary>Registra un producto al comienzo. Devuelve false si el código ya existe.</summary>
    public bool InsertarInicio(Producto producto)
    {
        if (BuscarProducto(producto.Codigo) != null) return false;

        NodoProducto nuevo = new NodoProducto(producto);
        nuevo.Siguiente = cabeza; // Primero se conserva la cabeza anterior.
        cabeza = nuevo;           // Después se actualiza la cabeza.
        return true;
    }

    /// <summary>Registra un producto al final. Devuelve false si el código ya existe.</summary>
    public bool InsertarFinal(Producto producto)
    {
        if (BuscarProducto(producto.Codigo) != null) return false;

        NodoProducto nuevo = new NodoProducto(producto);
        if (cabeza == null)
        {
            cabeza = nuevo;
            return true;
        }

        NodoProducto actual = cabeza;
        while (actual.Siguiente != null)
            actual = actual.Siguiente;

        actual.Siguiente = nuevo;
        return true;
    }

    /// <summary>Muestra todos los productos desde la cabeza.</summary>
    public void MostrarProductos()
    {
        if (EstaVacia())
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        Console.WriteLine("\nLISTADO DE PRODUCTOS");
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            Console.WriteLine(actual.Dato);
            actual = actual.Siguiente;
        }
    }

    /// <summary>Busca un producto por código. Devuelve null si no existe.</summary>
    public Producto? BuscarProducto(int codigo)
    {
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
                return actual.Dato;
            actual = actual.Siguiente;
        }
        return null;
    }

    /// <summary>Retira un producto por código conservando los enlaces.</summary>
    public bool EliminarProducto(int codigo)
    {
        NodoProducto? anterior = null;
        NodoProducto? actual = cabeza;

        while (actual != null)
        {
            if (actual.Dato.Codigo == codigo)
            {
                if (anterior == null)
                    cabeza = actual.Siguiente;             // Era el primero.
                else
                    anterior.Siguiente = actual.Siguiente; // Intermedio o último.
                return true;
            }
            anterior = actual;
            actual = actual.Siguiente;
        }
        return false; // Lista vacía o código inexistente.
    }

    /// <summary>Cambia las existencias. Falla si el código no existe o la cantidad es negativa.</summary>
    public bool ActualizarCantidad(int codigo, int nuevaCantidad)
    {
        Producto? producto = BuscarProducto(codigo);
        return producto != null && producto.CambiarCantidad(nuevaCantidad);
    }

    /// <summary>Cuenta las referencias de productos (nodos).</summary>
    public int ContarProductos()
    {
        int contador = 0;
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            contador++;
            actual = actual.Siguiente;
        }
        return contador;
    }

    /// <summary>Suma precio × cantidad de todos los nodos.</summary>
    public decimal CalcularValorInventario()
    {
        decimal total = 0;
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            total += actual.Dato.Precio * actual.Dato.Cantidad;
            actual = actual.Siguiente;
        }
        return total;
    }

    /// <summary>Devuelve el producto de mayor precio unitario (el primero si hay empate).</summary>
    public Producto? ProductoMasCaro()
    {
        if (cabeza == null) return null;

        Producto mayor = cabeza.Dato;
        NodoProducto? actual = cabeza.Siguiente;
        while (actual != null)
        {
            if (actual.Dato.Precio > mayor.Precio)
                mayor = actual.Dato;
            actual = actual.Siguiente;
        }
        return mayor;
    }

    /// <summary>Muestra los productos con cantidad menor que el límite (5).</summary>
    public void ProductosBajoStock(int limite = 5)
    {
        if (EstaVacia())
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        bool hayAlguno = false;
        NodoProducto? actual = cabeza;
        while (actual != null)
        {
            if (actual.Dato.Cantidad < limite)
            {
                Console.WriteLine(actual.Dato);
                hayAlguno = true;
            }
            actual = actual.Siguiente;
        }

        if (!hayAlguno)
            Console.WriteLine("No hay productos con bajo stock.");
    }

    /// <summary>
    /// Reto opcional: ordena de menor a mayor precio (ordenamiento por inserción),
    /// moviendo los nodos mediante sus referencias.
    /// </summary>
    public void OrdenarPorPrecio()
    {
        NodoProducto? ordenada = null; // Cabeza de la parte ya ordenada.
        NodoProducto? actual = cabeza;

        while (actual != null)
        {
            NodoProducto? siguiente = actual.Siguiente; // Guardar antes de cambiar el enlace.

            if (ordenada == null || actual.Dato.Precio < ordenada.Dato.Precio)
            {
                actual.Siguiente = ordenada;
                ordenada = actual;
            }
            else
            {
                NodoProducto posicion = ordenada;
                while (posicion.Siguiente != null &&
                       posicion.Siguiente.Dato.Precio <= actual.Dato.Precio)
                    posicion = posicion.Siguiente;

                actual.Siguiente = posicion.Siguiente;
                posicion.Siguiente = actual;
            }
            actual = siguiente;
        }
        cabeza = ordenada;
    }

    /// <summary>Reto opcional: invierte el orden de los nodos cambiando sus enlaces.</summary>
    public void Invertir()
    {
        NodoProducto? anterior = null;
        NodoProducto? actual = cabeza;

        while (actual != null)
        {
            NodoProducto? siguiente = actual.Siguiente;
            actual.Siguiente = anterior;
            anterior = actual;
            actual = siguiente;
        }
        cabeza = anterior;
    }
}
