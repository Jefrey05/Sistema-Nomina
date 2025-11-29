/*
 JEFREY ENCARNACION MEDINA 
 100687695
 */

namespace Sistema_Nomina.DAL;

// Define las operaciones disponibles para nóminas
public interface INominaRepository
{
    void Registrar(Nomina nomina);
    List<Nomina> ObtenerPorMesAnio(int mes, int anio);
    List<Nomina> ObtenerTodas();
    Nomina? ObtenerPorEmpleadoMesAnio(int empleadoId, int mes, int anio);
}
