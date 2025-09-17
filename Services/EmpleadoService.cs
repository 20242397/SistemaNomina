using PayrollSystem.Data;
using PayrollSystem.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PayrollSystem.Services
{
    public class EmpleadoService : IEmpleadoService
    {
        private readonly IEmpleadoRepository repo;

        public EmpleadoService(IEmpleadoRepository repository)
        {
            repo = repository;
        }

        public void AgregarEmpleado(Empleado emp)
        {
            if (repo.Find(emp.NumeroSeguroSocial) != null)
                throw new Exception("Ya existe un empleado con ese NSS.");
            repo.Add(emp);
        }

        public IEnumerable<Empleado> ListarEmpleados() => repo.GetAll();

        public Empleado BuscarEmpleado(string nss) => repo.Find(nss);

        public bool EliminarEmpleado(string nss) => repo.Delete(nss);

        public void ActualizarEmpleado(Empleado emp) => repo.Update(emp);

        public string GenerarReporte(bool guardarArchivo)
        {
            var empleados = repo.GetAll();
            if (!empleados.Any()) return "[No hay empleados registrados]";

            decimal total = 0m;
            var lines = new List<string>();
            foreach (var e in empleados)
            {
                decimal pago = e.CalcularPagoSemanal();
                total += pago;
                lines.Add($"{e.PrimerNombre} {e.ApellidoPaterno} | NSS: {e.NumeroSeguroSocial} | Tipo: {e.GetType().Name} | Pago: {pago:C}");
            }

            string reporte = string.Join(Environment.NewLine, lines) + Environment.NewLine + $"TOTAL A PAGAR: {total:C}";

            if (guardarArchivo)
            {
                var filename = $"ReporteNomina_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                File.WriteAllText(filename, reporte);
                return $"Reporte guardado en: {Path.GetFullPath(filename)}";
            }

            return reporte;
        }
    }
}

