/*
 JEFREY ENCARNACION MEDINA 
 100687695
 */



namespace Sistema_Nomina.BLL;

// Calcula el ISR según la tabla progresiva dominicana
public class CalculadoraISR
{
    // Calcula el ISR mensual basado en el salario anual
    public static decimal CalcularISRMensual(decimal salarioMensual)
    {
        decimal salarioAnual = salarioMensual * 12;
        decimal isrAnual = 0;

        // Tabla progresiva de ISR 
        // Hasta RD$416,220.00 anual - Exento
        if (salarioAnual <= 416220.00m)
        {
            isrAnual = 0;
        }
        // De RD$416,220.01 hasta RD$624,329.00 - 15%
        else if (salarioAnual <= 624329.00m)
        {
            decimal excedente = salarioAnual - 416220.00m;
            isrAnual = excedente * 0.15m;
        }
        // De RD$624,329.01 hasta RD$867,123.00 - 20%
        else if (salarioAnual <= 867123.00m)
        {
            decimal excedente = salarioAnual - 624329.00m;
            isrAnual = 31216.35m + (excedente * 0.20m);
        }
        // Más de RD$867,123.01 - 25%
        else
        {
            decimal excedente = salarioAnual - 867123.00m;
            isrAnual = 79776.15m + (excedente * 0.25m);
        }

        // Retorna el ISR mensual
        return Math.Round(isrAnual / 12, 2);
    }
}
