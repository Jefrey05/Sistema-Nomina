/*
 JEFREY ENCARNACION MEDINA 
 100687695
 */


using Microsoft.Data.Sqlite;
using Dapper;

namespace Sistema_Nomina.DAL;

// Maneja la conexión y estructura de la base de datos
public class DatabaseContext
{
    private readonly string _connectionString;

    public DatabaseContext(string dbPath = "nomina.db")
    {
        _connectionString = $"Data Source={dbPath}";
        InicializarBaseDatos();
    }

    // Crea las tablas si no existen
    private void InicializarBaseDatos()
    {
        using var connection = ObtenerConexion();
        connection.Open();

        // Tabla de empleados
        var crearTablaEmpleados = @"
            CREATE TABLE IF NOT EXISTS Empleados (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Codigo TEXT NOT NULL UNIQUE,
                Nombre TEXT NOT NULL,
                Departamento TEXT NOT NULL,
                SalarioBase REAL NOT NULL
            )";

        // Tabla de nóminas
        var crearTablaNominas = @"
            CREATE TABLE IF NOT EXISTS Nominas (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                EmpleadoId INTEGER NOT NULL,
                Mes INTEGER NOT NULL,
                Anio INTEGER NOT NULL,
                SalarioBruto REAL NOT NULL,
                AFP REAL NOT NULL,
                ARS REAL NOT NULL,
                ISR REAL NOT NULL,
                SalarioNeto REAL NOT NULL,
                FechaRegistro TEXT NOT NULL,
                FOREIGN KEY (EmpleadoId) REFERENCES Empleados(Id)
            )";

        connection.Execute(crearTablaEmpleados);
        connection.Execute(crearTablaNominas);
    }

    // Retorna una nueva conexión a la base de datos
    public SqliteConnection ObtenerConexion()
    {
        return new SqliteConnection(_connectionString);
    }
}
