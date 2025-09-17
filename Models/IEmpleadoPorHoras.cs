namespace PayrollSystem.Models
{
    public interface IEmpleadoPorHoras
    {
        decimal HorasTrabajadas { get; set; }
        decimal SueldoPorHora { get; set; }

        decimal CalcularPagoSemanal();
        string ObtenerDetalleCalculo();
    }
}