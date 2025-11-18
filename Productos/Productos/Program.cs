using System.Reflection;

class Producto {
    public string Nombre;
    public double Precio;
    public int Cantidad;

    public Producto(string nombre, double precio, int cantidad) {
        this.Nombre = nombre;
        this.Precio = precio;
        this.Cantidad = cantidad;
    
    }

}

class Inventario { 

    public List<Producto> inventario = new List<Producto>();

    public void Menu() {

        string opcion;
        do
        {

            Console.WriteLine(@"=====Seleccione una accion=====
1. Agregar
2. Listar
3. Calcular valor
4. Eliminar productos
5. Buscar producto
6. Salir
=======================");
            Console.WriteLine("Seleccione una opcion");
            opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Agregar();
                    break;
                case "2":
                    Listar();
                    break;
                case "3":
                    ValorTotal();
                    break;
                case "4":
                    Eliminar();
                    break;
                case "5":
                    InfoPro();
                    break;
                case "6":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Opcion invalida, vuelva  aintentarlo");
                    Console.ReadKey();
                    break;
            }

        }
        while (opcion != "6");


    }


    private void Agregar() {
        Console.Clear();

        Console.WriteLine("Ingrese el nombre del Producto");
        string nombre = Console.ReadLine();
        nombre = nombre.ToLower();
        if (string.IsNullOrEmpty(nombre)) {

            Console.WriteLine("El nombre no puede estar vacio");
            return;
        }

        Console.WriteLine("Ingrese el Precio del Producto");
        string entrada = Console.ReadLine();
        double precio=0;
        if (string.IsNullOrEmpty(entrada))
        {
            Console.WriteLine("EL precio no puede ser nulo");
            return;
        }
        else if (double.TryParse(entrada, out precio))
        {
            if (precio <= 0) {
                Console.WriteLine("El precio no puede ser menor a 0");
                return;
            }
        }
        else {
            Console.WriteLine("Dato incorrecto.");
            return;
        }

        Console.WriteLine("Ingrese la cantidad de productos");
        int cantidad=0;
        entrada = Console.ReadLine();
        if (string.IsNullOrEmpty(entrada))
        {
            Console.WriteLine("Ingrese un dato para continuar");
            return;
        }
        else if (int.TryParse(entrada, out cantidad))
        {
            if (cantidad <= 0)
            {
                Console.WriteLine("la cantidad de productos no puede ser menor a 0");
                return;
            }
        }
        else
        {
            Console.WriteLine("Dato incorrecto.");
            return;
        }

        inventario.Add( new Producto(nombre,precio,cantidad));
        Console.WriteLine("Producto agregado correctamente");
        OtroProduc();
    }

    private void Listar() {

        Console.Clear();
        Console.WriteLine("====Lista de productos====");
        Console.WriteLine("Nombre\t\tPrecio\t\tCantidad");
        if (inventario.Count == 0)
        {
            Console.WriteLine("**El inventario esta vacio**");
        }
        else {
            foreach (var item in inventario)
            {
                Console.WriteLine($"{item.Nombre}\t\t{item.Precio}\t\t{item.Cantidad}");
            }
        }
    }

    private Producto Buscar(string nombre)
    {
        Producto producto = inventario.FirstOrDefault(p => p.Nombre == nombre);
        return producto;
    }

    private void Eliminar() {
        Console.Clear();
        Console.WriteLine("Ingrese el nombre del producto a eliminar");
        string nombre = Console.ReadLine();
        nombre = nombre.ToLower();
        Producto producto = Buscar(nombre);
        if (producto == null)
        {
            Console.WriteLine("No se encontro el producto especificado");

        }
        else {
            inventario.Remove(producto);
            Console.WriteLine("Producto Eliminado correctamente");
        }

            
    }

    private void OtroProduc() {
        string entrada;

            Console.Clear();
            Console.WriteLine("Desea Agregar otro producto");
            Console.WriteLine("1.Si\t\t\t\t\t\t\t2.No");
            entrada = Console.ReadLine();
            switch (entrada)
            {
                case "1":
                    Agregar();
                    break;
                case "2":
                    Menu();
                    break;
                default:
                    Console.WriteLine("Opcion invalida, vuelva  aintentarlo");
                    Console.ReadKey();
                    break;
            }




    }

    private void InfoPro()
    {
        Console.Clear();
        Console.WriteLine("Ingrese el nombre del producto");
        string nombre = Console.ReadLine();
        nombre = nombre.ToLower();
        Producto producto = Buscar(nombre);
        Console.WriteLine("====Producto encontrado====");
        Console.WriteLine("Nombre\t\tPrecio\t\tCantidad");
        Console.WriteLine($"{producto.Nombre}\t\t{producto.Precio}\t\t{producto.Cantidad}");


    }

    private void ValorTotal() {
        Console.Clear();
        double valor=0;
        if (inventario.Count == 0)
        {
            Console.WriteLine("**El inventario esta vacio**");
        }
        else {

            foreach (var item in inventario)
            {
                valor = valor + (item.Precio * item.Cantidad);
            }
            Console.WriteLine($"===========================================");
            Console.WriteLine($"El Valor total del inventario es de {valor}");
            Console.WriteLine($"===========================================");

        }

    }

    static void Main(string[] args)
    {
        Inventario inventario = new Inventario();
        inventario.Menu();
    }

}
