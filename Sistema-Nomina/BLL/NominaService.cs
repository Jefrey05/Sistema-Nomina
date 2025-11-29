/*
 JEFREY ENCARNACION MEDINA 
 100687695
 */


using Sistema_Nomina.DAL;

namespace Sistema_Nomina.BLL;

// Servicio para procesar nóminas y generar reportes
public class NominaService
{
    private readonly INominaRepository _nominaRepository;
    private readonly IEmpleadoRepository _empleadoRepository;

    // Porcentajes de deducciones
    private const decimal PORCENTAJE_AFP = 2.87m;
    private const decimal PORCENTAJE_ARS = 3.04m;

    public NominaService(INominaRepository nominaRepository, IEmpleadoRepository empleadoRepository)
    {
        _nominaRepository = nominaRepository;
        _empleadoRepository = empleadoRepository;
    }

    // Procesa la nómina de un empleado para un mes específico
    public void ProcesarNomina(int empleadoId, int mes, int anio)
    {
        // Validar empleado
        var empleado = _empleadoRepository.ObtenerPorId(empleadoId);
        if (empleado == null)
            throw new InvalidOperationException("Empleado no encontrado");

        // Validar mes y año
        if (mes < 1 || mes > 12)
            throw new ArgumentException("El mes debe estar entre 1 y 12");

        if (anio < 2000 || anio > 2100)
            throw new ArgumentException("Año inválido");

        // Verificar si ya existe nómina para este mes
        var nominaExistente = _nominaRepository.ObtenerPorEmpleadoMesAnio(empleadoId, mes, anio);
        if (nominaExistente != null)
            throw new InvalidOperationException($"Ya existe una nómina para {empleado.Nombre} en {mes}/{anio}");

        // Calcular deducciones
        decimal salarioBruto = empleado.SalarioBase;
        decimal afp = Math.Round(salarioBruto * (PORCENTAJE_AFP / 100), 2);
        decimal ars = Math.Round(salarioBruto * (PORCENTAJE_ARS / 100), 2);
        decimal isr = CalculadoraISR.CalcularISRMensual(salarioBruto);
        decimal salarioNeto = salarioBruto - afp - ars - isr;

        // Crear registro de nómina
        var nomina = new Nomina
        {
            EmpleadoId = empleadoId,
            Mes = mes,
            Anio = anio,
            SalarioBruto = salarioBruto,
            AFP = afp,
            ARS = ars,
            ISR = isr,
            SalarioNeto = salarioNeto,
            FechaRegistro = DateTime.Now
        };

        _nominaRepository.Registrar(nomina);
    }

    // Obtiene el reporte de nómina de un mes específico
    public List<ReporteNominaItem> GenerarReporteMensual(int mes, int anio)
    {
        var nominas = _nominaRepository.ObtenerPorMesAnio(mes, anio);
        var reporte = new List<ReporteNominaItem>();

        foreach (var nomina in nominas)
        {
            var empleado = _empleadoRepository.ObtenerPorId(nomina.EmpleadoId);
            if (empleado != null)
            {
                reporte.Add(new ReporteNominaItem
                {
                    Empleado = empleado,
                    Nomina = nomina
                });
            }
        }

        return reporte;
    }

    // Calcula el total pagado en un mes
    public decimal CalcularTotalPagado(int mes, int anio)
    {
        var nominas = _nominaRepository.ObtenerPorMesAnio(mes, anio);
        return nominas.Sum(n => n.SalarioNeto);
    }
}

// Clase auxiliar para el reporte
public class ReporteNominaItem
{
    public Empleado Empleado { get; set; } = null!;
    public Nomina Nomina { get; set; } = null!;
}
