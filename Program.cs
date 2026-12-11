using System;
using System.Globalization;
using System.Text.RegularExpressions;

/// <summary>Menú, captura y validación de entradas.</summary>
class Program
{
    static void Main()
    {
        ListaProductos inventario = new ListaProductos();
        int opcion;
        do
        {
            Console.WriteLine("\n=== INVENTARIO INTELIGENTE ===");
            Console.WriteLine("1. Insertar al inicio");
            Console.WriteLine("2. Insertar al final");
            Console.WriteLine("3. Mostrar productos");
            Console.WriteLine("4. Buscar producto");
            Console.WriteLine("5. Eliminar producto");
            Console.WriteLine("6. Actualizar cantidad");
            Console.WriteLine("7. Contar productos");
            Console.WriteLine("8. Calcular valor del inventario");
            Console.WriteLine("9. Producto más caro");
            Console.WriteLine("10. Productos con bajo stock");
            Console.WriteLine("11. Ordenar por precio");
            Console.WriteLine("12. Invertir lista");
            Console.WriteLine("0. Salir");
            opcion = LeerEntero("Seleccione una opción: ");

            switch (opcion)
            {
                case 1:
                case 2:
                {
                    int codigo = LeerCodigo("Código: ");
                    if (inventario.BuscarProducto(codigo) != null)
                    {
                        Console.WriteLine("El código ya existe.");
                        break;
                    }
                    Producto producto = LeerProducto(codigo);
                    bool agregado = opcion == 1
                        ? inventario.InsertarInicio(producto)
                        : inventario.InsertarFinal(producto);
                    Console.WriteLine(agregado ? "Producto registrado." : "El código ya existe.");
                    break;
                }
                case 3:
                    inventario.MostrarProductos();
                    break;
                case 4:
                {
                    Producto? encontrado = inventario.BuscarProducto(LeerCodigo("Código a buscar: "));
                    Console.WriteLine(encontrado?.ToString() ?? "Producto no encontrado.");
                    break;
                }
                case 5:
                    Console.WriteLine(inventario.EliminarProducto(LeerCodigo("Código a eliminar: "))
                        ? "Producto eliminado."
                        : "El código no existe.");
                    break;
                case 6:
                {
                    int codigo = LeerCodigo("Código a actualizar: ");
                    if (inventario.BuscarProducto(codigo) == null)
                    {
                        Console.WriteLine("El código no existe.");
                        break;
                    }
                    inventario.ActualizarCantidad(codigo, LeerCantidad("Nueva cantidad: "));
                    Console.WriteLine("Cantidad actualizada.");
                    break;
                }
                case 7:
                    Console.WriteLine($"Total de referencias: {inventario.ContarProductos()}");
                    break;
                case 8:
                    Console.WriteLine("Valor total del inventario: " +
                        $"{Producto.FormatoPesos(inventario.CalcularValorInventario())} COP");
                    break;
                case 9:
                {
                    Producto? mayor = inventario.ProductoMasCaro();
                    Console.WriteLine(mayor?.ToString() ?? "El inventario está vacío.");
                    break;
                }
                case 10:
                    inventario.ProductosBajoStock();
                    break;
                case 11:
                    inventario.OrdenarPorPrecio();
                    inventario.MostrarProductos();
                    break;
                case 12:
                    inventario.Invertir();
                    inventario.MostrarProductos();
                    break;
                case 0:
                    Console.WriteLine("Programa finalizado.");
                    break;
                default:
                    Console.WriteLine("Opción incorrecta.");
                    break;
            }
        } while (opcion != 0);
    }

    /// <summary>Lee una línea. Si se cierra la entrada, termina el programa.</summary>
    static string LeerLinea(string mensaje)
    {
        Console.Write(mensaje);
        string? entrada = Console.ReadLine();
        if (entrada == null) Environment.Exit(0);
        return entrada.Trim();
    }

    /// <summary>Lee un entero sin provocar excepciones de formato.</summary>
    static int LeerEntero(string mensaje)
    {
        while (true)
        {
            if (int.TryParse(LeerLinea(mensaje), out int numero))
                return numero;
            Console.WriteLine("Ingrese un entero válido.");
        }
    }

    /// <summary>Lee un código mayor que cero.</summary>
    static int LeerCodigo(string mensaje)
    {
        while (true)
        {
            int codigo = LeerEntero(mensaje);
            if (codigo > 0) return codigo;
            Console.WriteLine("El código debe ser positivo.");
        }
    }

    /// <summary>Lee una cantidad que no sea negativa.</summary>
    static int LeerCantidad(string mensaje)
    {
        while (true)
        {
            int cantidad = LeerEntero(mensaje);
            if (cantidad >= 0) return cantidad;
            Console.WriteLine("La cantidad no puede ser negativa.");
        }
    }

    /// <summary>Lee un texto que no esté vacío.</summary>
    static string LeerTexto(string mensaje)
    {
        while (true)
        {
            string texto = LeerLinea(mensaje);
            if (texto.Length > 0) return texto;
            Console.WriteLine("Este campo no puede estar vacío.");
        }
    }

    /// <summary>
    /// Lee un precio mayor que cero en formato colombiano:
    /// 85000, 85.000 o 85.000,50 (punto de miles y coma decimal).
    /// </summary>
    static decimal LeerPrecio(string mensaje)
    {
        while (true)
        {
            string entrada = LeerLinea(mensaje);
            if (Regex.IsMatch(entrada, @"^([0-9]+|[0-9]{1,3}(\.[0-9]{3})+)(,[0-9]{1,2})?$") &&
                decimal.TryParse(entrada.Replace(".", "").Replace(',', '.'),
                    NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal precio) &&
                precio > 0 && precio <= 1_000_000_000_000m)
                return precio;
            Console.WriteLine("Ingrese un precio válido mayor que cero (ej. 85000 o 85.000).");
        }
    }

    /// <summary>Captura los demás datos de un producto con un código ya validado.</summary>
    static Producto LeerProducto(int codigo)
    {
        string nombre = LeerTexto("Nombre: ");
        string categoria = LeerTexto("Categoría: ");
        decimal precio = LeerPrecio("Precio (COP): ");
        int cantidad = LeerCantidad("Cantidad: ");
        return new Producto(codigo, nombre, categoria, precio, cantidad);
    }
}
