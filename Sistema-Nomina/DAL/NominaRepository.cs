/*
 JEFREY ENCARNACION MEDINA 
 100687695
 */

using Dapper;

namespace Sistema_Nomina.DAL;

// Implementa las operaciones de base de datos para nóminas
public class NominaRepository : INominaRepository
{
    private readonly DatabaseContext _context;

    public NominaRepository(DatabaseContext context)
    {
        _context = context;
    }

    public void Registrar(Nomina nomina)
    {
        using var connection = _context.ObtenerConexion();
        var sql = @"INSERT INTO Nominas 
                    (EmpleadoId, Mes, Anio, SalarioBruto, AFP, ARS, ISR, SalarioNeto, FechaRegistro) 
                    VALUES 
                    (@EmpleadoId, @Mes, @Anio, @SalarioBruto, @AFP, @ARS, @ISR, @SalarioNeto, @FechaRegistro)";
        connection.Execute(sql, nomina);
    }

    public List<Nomina> ObtenerPorMesAnio(int mes, int anio)
    {
        using var connection = _context.ObtenerConexion();
        var sql = "SELECT * FROM Nominas WHERE Mes = @Mes AND Anio = @Anio";
        return connection.Query<Nomina>(sql, new { Mes = mes, Anio = anio }).ToList();
    }

    public List<Nomina> ObtenerTodas()
    {
        using var connection = _context.ObtenerConexion();
        var sql = "SELECT * FROM Nominas ORDER BY Anio DESC, Mes DESC";
        return connection.Query<Nomina>(sql).ToList();
    }

    public Nomina? ObtenerPorEmpleadoMesAnio(int empleadoId, int mes, int anio)
    {
        using var connection = _context.ObtenerConexion();
        var sql = "SELECT * FROM Nominas WHERE EmpleadoId = @EmpleadoId AND Mes = @Mes AND Anio = @Anio";
        return connection.QueryFirstOrDefault<Nomina>(sql, new { EmpleadoId = empleadoId, Mes = mes, Anio = anio });
    }
}
