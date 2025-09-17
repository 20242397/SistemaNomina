using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Globalization;


namespace PayrollSystem.Models
{
    class EmpleadoAsalariado : Empleado
    {
        public decimal SalarioSemanal { get; set; }
        public override decimal CalcularPagoSemanal() => SalarioSemanal;
        public override string ObtenerDetalleCalculo()
            => $"Pago = salarioSemanal = {SalarioSemanal:C}";
    }

}
