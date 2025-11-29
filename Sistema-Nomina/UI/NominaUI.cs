/*
 JEFREY ENCARNACION MEDINA 
 100687695
 */


using Sistema_Nomina.DAL;
using Sistema_Nomina.BLL;

namespace Sistema_Nomina.UI;

// Maneja la interfaz de usuario para nóminas
public class NominaUI
{
    private readonly NominaService _nominaService;
    private readonly EmpleadoService _empleadoService;

    public NominaUI(NominaService nominaService, EmpleadoService empleadoService)
    {
        _nominaService = nominaService;
        _empleadoService = empleadoService;
    }

    // Muestra el menú de nómina
    public void MostrarMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║      GESTIÓN DE NÓMINA                 ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("1. Procesar nómina de un empleado");
            Console.WriteLine("2. Procesar nómina de todos los empleados");
            Console.WriteLine("3. Ver reporte mensual");
            Console.WriteLine("0. Volver al menú principal");
            Console.WriteLine();
            Console.Write("Seleccione una opción: ");

            var opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    ProcesarNominaIndividual();
                    break;
                case "2":
                    ProcesarNominaTodos();
                    break;
                case "3":
                    VerReporteMensual();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Opción inválida");
                    Console.ReadKey();
                    break;
            }
        }
    }

    // Procesa la nómina de un empleado
    private void ProcesarNominaIndividual()
    {
        Console.Clear();
        Console.WriteLine("═══ PROCESAR NÓMINA INDIVIDUAL ═══");
        Console.WriteLine();

        // Mostrar empleados disponibles
        var empleados = _empleadoService.ObtenerTodosLosEmpleados();
        if (empleados.Count == 0)
        {
            Console.WriteLine("No hay empleados registrados");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("Empleados disponibles:");
        foreach (var emp in empleados)
        {
            Console.WriteLine($"{emp.Id}. {emp.Nombre} - {emp.Departamento}");
        }

        Console.WriteLine();
        Console.Write("Ingrese el ID del empleado: ");
        if (!int.TryParse(Console.ReadLine(), out int empleadoId))
        {
            Console.WriteLine("ID inválido");
            Console.ReadKey();
            return;
        }

        Console.Write("Mes (1-12): ");
        if (!int.TryParse(Console.ReadLine(), out int mes))
        {
            Console.WriteLine("Mes inválido");
            Console.ReadKey();
            return;
        }

        Console.Write("Año: ");
        if (!int.TryParse(Console.ReadLine(), out int anio))
        {
            Console.WriteLine("Año inválido");
            Console.ReadKey();
            return;
        }

        try
        {
            _nominaService.ProcesarNomina(empleadoId, mes, anio);
            Console.WriteLine();
            Console.WriteLine("✓ Nómina procesada exitosamente");
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.ReadKey();
    }

    // Procesa la nómina de todos los empleados
    private void ProcesarNominaTodos()
    {
        Console.Clear();
        Console.WriteLine("═══ PROCESAR NÓMINA DE TODOS ═══");
        Console.WriteLine();

        Console.Write("Mes (1-12): ");
        if (!int.TryParse(Console.ReadLine(), out int mes))
        {
            Console.WriteLine("Mes inválido");
            Console.ReadKey();
            return;
        }

        Console.Write("Año: ");
        if (!int.TryParse(Console.ReadLine(), out int anio))
        {
            Console.WriteLine("Año inválido");
            Console.ReadKey();
            return;
        }

        var empleados = _empleadoService.ObtenerTodosLosEmpleados();
        int procesados = 0;
        int errores = 0;

        Console.WriteLine();
        Console.WriteLine("Procesando nóminas...");
        Console.WriteLine();

        foreach (var empleado in empleados)
        {
            try
            {
                _nominaService.ProcesarNomina(empleado.Id, mes, anio);
                Console.WriteLine($"✓ {empleado.Nombre}");
                procesados++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ {empleado.Nombre}: {ex.Message}");
                errores++;
            }
        }

        Console.WriteLine();
        Console.WriteLine($"Procesados: {procesados} | Errores: {errores}");
        Console.ReadKey();
    }

    // Muestra el reporte mensual de nómina
    private void VerReporteMensual()
    {
        Console.Clear();
        Console.WriteLine("═══ REPORTE MENSUAL DE NÓMINA ═══");
        Console.WriteLine();

        Console.Write("Mes (1-12): ");
        if (!int.TryParse(Console.ReadLine(), out int mes))
        {
            Console.WriteLine("Mes inválido");
            Console.ReadKey();
            return;
        }

        Console.Write("Año: ");
        if (!int.TryParse(Console.ReadLine(), out int anio))
        {
            Console.WriteLine("Año inválido");
            Console.ReadKey();
            return;
        }

        var reporte = _nominaService.GenerarReporteMensual(mes, anio);

        Console.Clear();
        Console.WriteLine($"═══ REPORTE DE NÓMINA - {mes:00}/{anio} ═══");
        Console.WriteLine();

        if (reporte.Count == 0)
        {
            Console.WriteLine("No hay registros de nómina para este período");
        }
        else
        {
            // Encabezado
            Console.WriteLine($"{"Empleado",-30} {"Salario Bruto",15} {"AFP",12} {"ARS",12} {"ISR",12} {"Salario Neto",15}");
            Console.WriteLine(new string('=', 100));

            decimal totalBruto = 0;
            decimal totalAFP = 0;
            decimal totalARS = 0;
            decimal totalISR = 0;
            decimal totalNeto = 0;

            // Detalle
            foreach (var item in reporte)
            {
                Console.WriteLine($"{item.Empleado.Nombre,-30} {item.Nomina.SalarioBruto,15:C} {item.Nomina.AFP,12:C} {item.Nomina.ARS,12:C} {item.Nomina.ISR,12:C} {item.Nomina.SalarioNeto,15:C}");

                totalBruto += item.Nomina.SalarioBruto;
                totalAFP += item.Nomina.AFP;
                totalARS += item.Nomina.ARS;
                totalISR += item.Nomina.ISR;
                totalNeto += item.Nomina.SalarioNeto;
            }

            // Totales
            Console.WriteLine(new string('=', 100));
            Console.WriteLine($"{"TOTALES",-30} {totalBruto,15:C} {totalAFP,12:C} {totalARS,12:C} {totalISR,12:C} {totalNeto,15:C}");
            Console.WriteLine();
            Console.WriteLine($"Total de empleados: {reporte.Count}");
            Console.WriteLine($"Total pagado por la empresa: {totalNeto:C}");
        }

        Console.WriteLine();
        Console.WriteLine("Presione cualquier tecla para continuar...");
        Console.ReadKey();
    }
}
