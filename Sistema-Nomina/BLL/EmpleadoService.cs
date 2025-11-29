/*
 JEFREY ENCARNACION MEDINA 
 100687695
 */


using Sistema_Nomina.DAL;

namespace Sistema_Nomina.BLL;

// Servicio para gestionar empleados con validaciones
public class EmpleadoService
{
    private readonly IEmpleadoRepository _repository;

    public EmpleadoService(IEmpleadoRepository repository)
    {
        _repository = repository;
    }

    // Agrega un nuevo empleado con validaciones
    public void AgregarEmpleado(string codigo, string nombre, string departamento, decimal salarioBase)
    {
        // Validar datos
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ArgumentException("El código no puede estar vacío");

        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre no puede estar vacío");

        if (string.IsNullOrWhiteSpace(departamento))
            throw new ArgumentException("El departamento no puede estar vacío");

        if (salarioBase <= 0)
            throw new ArgumentException("El salario debe ser mayor a cero");

        // Verificar duplicados
        if (_repository.ExisteCodigo(codigo))
            throw new InvalidOperationException($"Ya existe un empleado con el código {codigo}");

        // Crear y guardar empleado
        var empleado = new Empleado
        {
            Codigo = codigo,
            Nombre = nombre,
            Departamento = departamento,
            SalarioBase = salarioBase
        };

        _repository.Agregar(empleado);
    }

    // Actualiza un empleado existente
    public void ActualizarEmpleado(int id, string codigo, string nombre, string departamento, decimal salarioBase)
    {
        var empleado = _repository.ObtenerPorId(id);
        if (empleado == null)
            throw new InvalidOperationException("Empleado no encontrado");

        // Validar datos
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre no puede estar vacío");

        if (string.IsNullOrWhiteSpace(departamento))
            throw new ArgumentException("El departamento no puede estar vacío");

        if (salarioBase <= 0)
            throw new ArgumentException("El salario debe ser mayor a cero");

        // Actualizar datos
        empleado.Codigo = codigo;
        empleado.Nombre = nombre;
        empleado.Departamento = departamento;
        empleado.SalarioBase = salarioBase;

        _repository.Actualizar(empleado);
    }

    // Elimina un empleado
    public void EliminarEmpleado(int id)
    {
        var empleado = _repository.ObtenerPorId(id);
        if (empleado == null)
            throw new InvalidOperationException("Empleado no encontrado");

        _repository.Eliminar(id);
    }

    // Obtiene todos los empleados
    public List<Empleado> ObtenerTodosLosEmpleados()
    {
        return _repository.ObtenerTodos();
    }

    // Busca un empleado por ID
    public Empleado? BuscarPorId(int id)
    {
        return _repository.ObtenerPorId(id);
    }

    // Busca un empleado por código
    public Empleado? BuscarPorCodigo(string codigo)
    {
        return _repository.ObtenerPorCodigo(codigo);
    }
}
