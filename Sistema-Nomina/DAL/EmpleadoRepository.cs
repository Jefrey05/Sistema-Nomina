/*
 JEFREY ENCARNACION MEDINA 
 100687695
 */

using Dapper;

namespace Sistema_Nomina.DAL;

// Implementa las operaciones de base de datos para empleados
public class EmpleadoRepository : IEmpleadoRepository
{
    private readonly DatabaseContext _context;

    public EmpleadoRepository(DatabaseContext context)
    {
        _context = context;
    }

    public void Agregar(Empleado empleado)
    {
        using var connection = _context.ObtenerConexion();
        var sql = @"INSERT INTO Empleados (Codigo, Nombre, Departamento, SalarioBase) 
                    VALUES (@Codigo, @Nombre, @Departamento, @SalarioBase)";
        connection.Execute(sql, empleado);
    }

    public Empleado? ObtenerPorId(int id)
    {
        using var connection = _context.ObtenerConexion();
        var sql = "SELECT * FROM Empleados WHERE Id = @Id";
        return connection.QueryFirstOrDefault<Empleado>(sql, new { Id = id });
    }

    public Empleado? ObtenerPorCodigo(string codigo)
    {
        using var connection = _context.ObtenerConexion();
        var sql = "SELECT * FROM Empleados WHERE Codigo = @Codigo";
        return connection.QueryFirstOrDefault<Empleado>(sql, new { Codigo = codigo });
    }

    public List<Empleado> ObtenerTodos()
    {
        using var connection = _context.ObtenerConexion();
        var sql = "SELECT * FROM Empleados ORDER BY Nombre";
        return connection.Query<Empleado>(sql).ToList();
    }

    public void Actualizar(Empleado empleado)
    {
        using var connection = _context.ObtenerConexion();
        var sql = @"UPDATE Empleados 
                    SET Codigo = @Codigo, Nombre = @Nombre, 
                        Departamento = @Departamento, SalarioBase = @SalarioBase 
                    WHERE Id = @Id";
        connection.Execute(sql, empleado);
    }

    public void Eliminar(int id)
    {
        using var connection = _context.ObtenerConexion();
        var sql = "DELETE FROM Empleados WHERE Id = @Id";
        connection.Execute(sql, new { Id = id });
    }

    public bool ExisteCodigo(string codigo)
    {
        using var connection = _context.ObtenerConexion();
        var sql = "SELECT COUNT(*) FROM Empleados WHERE Codigo = @Codigo";
        var count = connection.ExecuteScalar<int>(sql, new { Codigo = codigo });
        return count > 0;
    }
}
