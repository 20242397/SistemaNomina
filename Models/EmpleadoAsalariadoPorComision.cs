using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrollSystem.Models
{
    
        class EmpleadoAsalariadoPorComision : EmpleadoPorComision
        {
            public decimal SalarioBase { get; set; }

            public override decimal CalcularPagoSemanal()
            {
                decimal comision = base.CalcularPagoSemanal();
                decimal adicional = SalarioBase * 0.10m;
                return comision + SalarioBase + adicional;
            }

            public override string ObtenerDetalleCalculo()
            {
                decimal comision = base.CalcularPagoSemanal();
                decimal adicional = SalarioBase * 0.10m;
                return $"Pago = comision({comision:C}) + salarioBase({SalarioBase:C}) + 10% salarioBase({adicional:C}) = {CalcularPagoSemanal():C}";
            }
        }

    
}
