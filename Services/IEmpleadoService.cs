using PayrollSystem.Models;
using System.Collections.Generic;

namespace PayrollSystem.Services
{
    public interface IEmpleadoService
    {
        void AgregarEmpleado(Empleado emp);
        IEnumerable<Empleado> ListarEmpleados();
        Empleado BuscarEmpleado(string nss);
        bool EliminarEmpleado(string nss);
        void ActualizarEmpleado(Empleado emp);
        string GenerarReporte(bool guardarArchivo);
    }
}
