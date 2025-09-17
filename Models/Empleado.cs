using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace PayrollSystem
{
    // Clase base abstracta Empleado
  public abstract class Empleado
    {
        public string PrimerNombre { get; set; } = "";
        public string ApellidoPaterno { get; set; } = "";
        public string NumeroSeguroSocial { get; set; } = ""; // identificador único
        public abstract decimal CalcularPagoSemanal();
        public abstract string ObtenerDetalleCalculo();

        public override string ToString()
        {
            return $"{PrimerNombre} {ApellidoPaterno} | NSS: {NumeroSeguroSocial} | Tipo: {this.GetType().Name}";
        }
    }

}