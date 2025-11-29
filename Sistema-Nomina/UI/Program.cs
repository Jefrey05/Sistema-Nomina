/*
 JEFREY ENCARNACION MEDINA 
 100687695
 */


using Sistema_Nomina.DAL;
using Sistema_Nomina.BLL;

namespace Sistema_Nomina.UI;

// Punto de entrada de la aplicación
class Program
{
    static void Main(string[] args)
    {
        // Configurar consola
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Inicializar base de datos y repositorios
        var dbContext = new DatabaseContext();
        var empleadoRepo = new EmpleadoRepository(dbContext);
        var nominaRepo = new NominaRepository(dbContext);

        // Inicializar servicios
        var empleadoService = new EmpleadoService(empleadoRepo);
        var nominaService = new NominaService(nominaRepo, empleadoRepo);

        // Inicializar interfaces de usuario
        var empleadoUI = new EmpleadoUI(empleadoService);
        var nominaUI = new NominaUI(nominaService, empleadoService);

        // Mostrar menú principal
        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║   SISTEMA DE NÓMINA                                ║");
            Console.WriteLine("║   Servicios Corporativos Caribe SRL                ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("1. Gestión de Empleados");
            Console.WriteLine("2. Gestión de Nómina");
            Console.WriteLine("0. Salir");
            Console.WriteLine();
            Console.Write("Seleccione una opción: ");

            var opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    empleadoUI.MostrarMenu();
                    break;
                case "2":
                    nominaUI.MostrarMenu();
                    break;
                case "0":
                    Console.WriteLine();
                    Console.WriteLine("¡Hasta luego!");
                    return;
                default:
                    Console.WriteLine("Opción inválida. Presione cualquier tecla...");
                    Console.ReadKey();
                    break;
            }
        }
    }
}
