using NominaConsola;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




class Program
{
    static void Main(string[] args)
    {
        //data de empleados
        const decimal tarifaHora = 170m;
        const decimal sueldoBase = 6800m;
        const decimal precioProducto = 2000m;
        const decimal porcentajeComision = 0.30m;

        Console.WriteLine("Ingrese su nombre: ");
        string nombre = Console.ReadLine();

        Console.WriteLine("Seleccione el tipo de empleado:)");
        Console.WriteLine("1. Empleado por hora");
        Console.WriteLine("2. Empleado fijo");
        Console.WriteLine("3. Empleado por venta");
        Console.WriteLine("4. Empleado fijo y vendedor");
        Console.Write("Opción: ");
        int opcion = int.Parse(Console.ReadLine());
        Empleado empleado = null;
        
        switch (opcion)
        {
            case 1:
                Console.Write("Ingrese las horas trabajadas: ");
                int horas = int.Parse(Console.ReadLine());
                empleado = new empleadoHora(tarifaHora, horas);
                break;
            case 2:
                empleado = new empleadoFijo(sueldoBase);
                break;
            case 3:
                Console.Write("Ingrese la cantidad vendida: ");
                int cantidadVendida = int.Parse(Console.ReadLine());
                empleado = new empleadoVenta(cantidadVendida, precioProducto, porcentajeComision);
                break;
            case 4:
                Console.Write("Ingrese la cantidad vendida: ");
                cantidadVendida = int.Parse(Console.ReadLine());
                empleado = new empleadoFijoVendedor(sueldoBase, cantidadVendida, precioProducto, porcentajeComision);
                break;
            default:
                Console.WriteLine("Opción no válida.");
                return;
        }
        empleado.Nombre = nombre;
        Console.WriteLine(empleado.ObtenerDetalles());

    }
}