using System;
using TiendaPOOII_Notificaciones;

namespace TiendaPOOII_Notificacion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Menu");
                Console.WriteLine("1. Agregar producto");
                Console.WriteLine("2. Eliminar producto");
                Console.WriteLine("3. Notificar por correo");
                Console.WriteLine("4. Notificar en consola");
                Console.WriteLine("5. Notificar en log");
                Console.WriteLine("6. Mostrar productos");
                Console.WriteLine("7. Salir");
                Console.Write("Seleccione una opción: ");
                Notificador notificador;
                Acciones a = new Acciones();
                int opcion = Convert.ToInt32(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Nombre del producto:");
                        string nombre = Console.ReadLine();
                        Console.WriteLine("Precio del producto:");
                        double precio = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Stock del producto:");
                        int stock = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Categoría del producto:");
                        string categoria = Console.ReadLine();
                        Console.WriteLine("¿Desea agregar garantía extendida?:");
                        int garantia = Convert.ToInt32(Console.ReadLine());

                        a.Agregar(new ProductoElectronico(nombre, precio, stock, categoria, garantia));
                        break;
                    case 2:
                        Console.WriteLine("Nombre del producto a eliminar:");
                        string nombreEliminar = Console.ReadLine();
                        a.Eliminar(nombreEliminar);
                        break;
                    case 3:
                        notificador = new NotificadorCorreo();
                        notificador.Enviar("Notificación por correo.");
                        break;
                    case 4:
                        notificador = new NotificadorConsola();
                        notificador.Enviar("Notificación en consola.");
                        break;
                    case 5:
                        notificador = new NotificadorLog();
                        notificador.Enviar("Notificación en log.");
                        break;
                    case 6:
                        a.MostrarProductos();
                        break;
                    case 7:
                            return;
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        return;
                }


            }
            
        }
    }
}
