/*
 JEFREY ENCARNACION MEDINA 
 100687695
 */

namespace Sistema_Nomina.DAL;

// Define las operaciones disponibles para empleados
public interface IEmpleadoRepository
{
    void Agregar(Empleado empleado);
    Empleado? ObtenerPorId(int id);
    Empleado? ObtenerPorCodigo(string codigo);
    List<Empleado> ObtenerTodos();
    void Actualizar(Empleado empleado);
    void Eliminar(int id);
    bool ExisteCodigo(string codigo);
}
