using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrollSystem.Models
{
    public class EmpleadoPorHoras : Empleado
    {

        public decimal SueldoPorHora { get; set; }
        public decimal HorasTrabajadas { get; set; }

        public override decimal CalcularPagoSemanal()
        {
            if (HorasTrabajadas <= 40)
                return SueldoPorHora * HorasTrabajadas;
            decimal horasExtra = HorasTrabajadas - 40;
            return (SueldoPorHora * 40m) + (SueldoPorHora * 1.5m * horasExtra);
        }

        public override string ObtenerDetalleCalculo()
        {
            if (HorasTrabajadas <= 40)
                return $"Pago = sueldoPorHora({SueldoPorHora:C}) * horasTrabajadas({HorasTrabajadas}) = {CalcularPagoSemanal():C}";
            decimal horasExtra = HorasTrabajadas - 40;
            var normales = SueldoPorHora * 40m;
            var extra = SueldoPorHora * 1.5m * horasExtra;
            return $"Pago = normales({normales:C}) + extra({extra:C}) = {CalcularPagoSemanal():C}";
        }
    }
}

