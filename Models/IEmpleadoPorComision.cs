namespace PayrollSystem.Models
{
    public interface IEmpleadoPorComision
    {
        decimal TarifaComision { get; set; }
        decimal VentasBrutas { get; set; }

        decimal CalcularPagoSemanal();
        string ObtenerDetalleCalculo();
    }
}