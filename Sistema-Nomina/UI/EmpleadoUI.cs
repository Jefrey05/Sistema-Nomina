/*
 JEFREY ENCARNACION MEDINA 
 100687695
 */


using Sistema_Nomina.DAL;
using Sistema_Nomina.BLL;

namespace Sistema_Nomina.UI;

// Maneja la interfaz de usuario para empleados
public class EmpleadoUI
{
    private readonly EmpleadoService _service;

    public EmpleadoUI(EmpleadoService service)
    {
        _service = service;
    }

    // Muestra el menú de empleados
    public void MostrarMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║      GESTIÓN DE EMPLEADOS              ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("1. Agregar empleado");
            Console.WriteLine("2. Listar empleados");
            Console.WriteLine("3. Buscar empleado");
            Console.WriteLine("4. Editar empleado");
            Console.WriteLine("5. Eliminar empleado");
            Console.WriteLine("0. Volver al menú principal");
            Console.WriteLine();
            Console.Write("Seleccione una opción: ");

            var opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    AgregarEmpleado();
                    break;
                case "2":
                    ListarEmpleados();
                    break;
                case "3":
                    BuscarEmpleado();
                    break;
                case "4":
                    EditarEmpleado();
                    break;
                case "5":
                    EliminarEmpleado();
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

    // Agrega un nuevo empleado
    private void AgregarEmpleado()
    {
        Console.Clear();
        Console.WriteLine("═══ AGREGAR EMPLEADO ═══");
        Console.WriteLine();

        try
        {
            Console.Write("Código: ");
            var codigo = Console.ReadLine() ?? "";

            Console.Write("Nombre: ");
            var nombre = Console.ReadLine() ?? "";

            Console.Write("Departamento: ");
            var departamento = Console.ReadLine() ?? "";

            Console.Write("Salario Base: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal salario))
            {
                Console.WriteLine("Error: Salario inválido");
                Console.ReadKey();
                return;
            }

            _service.AgregarEmpleado(codigo, nombre, departamento, salario);
            Console.WriteLine();
            Console.WriteLine("✓ Empleado agregado exitosamente");
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.ReadKey();
    }

    // Lista todos los empleados
    private void ListarEmpleados()
    {
        Console.Clear();
        Console.WriteLine("═══ LISTA DE EMPLEADOS ═══");
        Console.WriteLine();

        var empleados = _service.ObtenerTodosLosEmpleados();

        if (empleados.Count == 0)
        {
            Console.WriteLine("No hay empleados registrados");
        }
        else
        {
            Console.WriteLine($"{"ID",-5} {"Código",-10} {"Nombre",-30} {"Departamento",-20} {"Salario",15}");
            Console.WriteLine(new string('-', 85));

            foreach (var emp in empleados)
            {
                Console.WriteLine($"{emp.Id,-5} {emp.Codigo,-10} {emp.Nombre,-30} {emp.Departamento,-20} {emp.SalarioBase,15:C}");
            }

            Console.WriteLine();
            Console.WriteLine($"Total de empleados: {empleados.Count}");
        }

        Console.WriteLine();
        Console.WriteLine("Presione cualquier tecla para continuar...");
        Console.ReadKey();
    }

    // Busca un empleado por código
    private void BuscarEmpleado()
    {
        Console.Clear();
        Console.WriteLine("═══ BUSCAR EMPLEADO ═══");
        Console.WriteLine();

        Console.Write("Ingrese el código del empleado: ");
        var codigo = Console.ReadLine() ?? "";

        var empleado = _service.BuscarPorCodigo(codigo);

        if (empleado == null)
        {
            Console.WriteLine("Empleado no encontrado");
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine($"ID: {empleado.Id}");
            Console.WriteLine($"Código: {empleado.Codigo}");
            Console.WriteLine($"Nombre: {empleado.Nombre}");
            Console.WriteLine($"Departamento: {empleado.Departamento}");
            Console.WriteLine($"Salario Base: {empleado.SalarioBase:C}");
        }

        Console.WriteLine();
        Console.ReadKey();
    }

    // Edita un empleado existente
    private void EditarEmpleado()
    {
        Console.Clear();
        Console.WriteLine("═══ EDITAR EMPLEADO ═══");
        Console.WriteLine();

        Console.Write("Ingrese el ID del empleado: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID inválido");
            Console.ReadKey();
            return;
        }

        var empleado = _service.BuscarPorId(id);
        if (empleado == null)
        {
            Console.WriteLine("Empleado no encontrado");
            Console.ReadKey();
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Empleado actual: {empleado.Nombre}");
        Console.WriteLine();

        try
        {
            Console.Write($"Código [{empleado.Codigo}]: ");
            var codigo = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(codigo)) codigo = empleado.Codigo;

            Console.Write($"Nombre [{empleado.Nombre}]: ");
            var nombre = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nombre)) nombre = empleado.Nombre;

            Console.Write($"Departamento [{empleado.Departamento}]: ");
            var departamento = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(departamento)) departamento = empleado.Departamento;

            Console.Write($"Salario Base [{empleado.SalarioBase}]: ");
            var salarioStr = Console.ReadLine();
            decimal salario = empleado.SalarioBase;
            if (!string.IsNullOrWhiteSpace(salarioStr))
            {
                if (!decimal.TryParse(salarioStr, out salario))
                {
                    Console.WriteLine("Salario inválido");
                    Console.ReadKey();
                    return;
                }
            }

            _service.ActualizarEmpleado(id, codigo, nombre, departamento, salario);
            Console.WriteLine();
            Console.WriteLine("✓ Empleado actualizado exitosamente");
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.ReadKey();
    }

    // Elimina un empleado
    private void EliminarEmpleado()
    {
        Console.Clear();
        Console.WriteLine("═══ ELIMINAR EMPLEADO ═══");
        Console.WriteLine();

        Console.Write("Ingrese el ID del empleado: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID inválido");
            Console.ReadKey();
            return;
        }

        var empleado = _service.BuscarPorId(id);
        if (empleado == null)
        {
            Console.WriteLine("Empleado no encontrado");
            Console.ReadKey();
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"¿Está seguro de eliminar a {empleado.Nombre}? (S/N): ");
        var confirmacion = Console.ReadLine()?.ToUpper();

        if (confirmacion == "S")
        {
            try
            {
                _service.EliminarEmpleado(id);
                Console.WriteLine("✓ Empleado eliminado exitosamente");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("Operación cancelada");
        }

        Console.ReadKey();
    }
}
