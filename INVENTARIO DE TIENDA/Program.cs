using System.Collections.Generic;
using System.Runtime.InteropServices;


int opcion;
do
{
    Dictionary<int, Producto> Productos = new Dictionary<int, Producto>();

    Console.WriteLine("1-AGREGAR PRODUCTO");
    Console.WriteLine("2-MODIFICAR PRODUCTO");
    Console.WriteLine("3-ELIMINAR PRODUCTO");
    Console.WriteLine("4-BUSCAR PRODUCTO");
    Console.WriteLine("5-MOSTRAR TODOS LOS PRODCUTOS");
    Console.WriteLine("6-REGISTRAR VENTA");
    Console.WriteLine("7-REGISTRAR COMPRA O INGRESO DE INVENTARIO");
    Console.WriteLine("8-MOSTRAR EL PRUDUCTO MAS CARO");
    Console.WriteLine("9-MOSTRAR EL PRODCUTO CON MENOR EXISTENCIA");
    Console.WriteLine("10-MOSTRAR EL VALOR TOTAL DEL INVENTARIO");
    Console.WriteLine("11-SALIR");
    Console.Write("OPCION: ");
    opcion = int.Parse(Console.ReadLine());
    Console.Clear();

    switch (opcion)
    {
        case 1://agregar
         

            Console.WriteLine("--AGREGAR PRODUCTOS--");
            Console.WriteLine("\n¿CAUNTO PRODUCTOS DESEA AGREGAR?:"); int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Producto p = new Producto();
                Console.WriteLine($"\nPRODUCTO {i + 1}");
                Console.WriteLine("CODIGO: "); p.Codigo = int.Parse(Console.ReadLine());
                Console.WriteLine("NOMBRE: "); p.Nombre = Console.ReadLine();
                Console.WriteLine("PRECIO: "); p.Precio = double.Parse(Console.ReadLine());
                Console.WriteLine("CANTIDAD: "); p.Cantidad = int.Parse(Console.ReadLine());
                Productos[p.Codigo] = p;
                Console.Clear();
            }
            break;

        case 2://modificar
            Console.WriteLine("--MODIFICAR DATOS--");
            break;

        case 3://eliminar
            break;

        case 4://buscar
            break;

        case 5://mostrar productos
            Console.WriteLine("\n--INVENTARIO--");
           foreach (var item in Productos)
            {
                item.Value.MostrarDatos();
            }
                
            
            Console.WriteLine("preione ");
            string tec=Console.ReadLine();
            Console.Clear();
            break;

        case 6://registrar venta
            break;

        case 7://registrar compra
            break;

        case 8://mostrar mas caro
            break;

        case 9://mostrar con menor excisatencia
            break;

        case 10://mostrar valor total
            break;

        default:
            break;

    }

} while (opcion != 11); 

public class Producto()
{
    public int Codigo;
    public string Nombre;
    public double Precio;
    public int Cantidad;

    public void MostrarDatos()
    {
        Console.WriteLine($"CODIGO: {Codigo} | NOMBRE: {Nombre} | PRECIO: {Precio} | CANTIDAD: {Cantidad}");
    }

}