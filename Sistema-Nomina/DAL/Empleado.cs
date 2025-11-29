/*
 JEFREY ENCARNACION MEDINA 
 100687695
 */

namespace Sistema_Nomina.DAL;

// Representa un empleado en el sistema
public class Empleado
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Departamento { get; set; } = string.Empty;
    public decimal SalarioBase { get; set; }
}
