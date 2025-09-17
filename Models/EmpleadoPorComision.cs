using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrollSystem.Models
{
    public class EmpleadoPorComision : Empleado

    {

        public decimal VentasBrutas { get; set; }
        public decimal TarifaComision { get; set; } // ej: 0.06m para 6%

        public override decimal CalcularPagoSemanal() => VentasBrutas * TarifaComision;
        public override string ObtenerDetalleCalculo()
            => $"Pago = ventasBrutas({VentasBrutas:C}) * tarifaComision({TarifaComision:P}) = {CalcularPagoSemanal():C}";


    }
}

