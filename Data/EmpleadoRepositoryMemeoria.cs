using PayrollSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace PayrollSystem.Data
{
    public class EmpleadoRepositoryMemoria : IEmpleadoRepository
    {
        private readonly List<Empleado> empleados = new List<Empleado>();

        IEnumerable<Empleado> IEmpleadoRepository.GetAll() => empleados;
        Empleado IEmpleadoRepository.Find(string nss) => empleados.FirstOrDefault(e => e.NumeroSeguroSocial == nss);

        void IEmpleadoRepository.Add(Empleado emp)
        {
            empleados.Add(emp);
        }

        void IEmpleadoRepository.Update(Empleado emp)
        {
            var existente = ((IEmpleadoRepository)this).Find(emp.NumeroSeguroSocial);
            if (existente != null)
            {
                empleados.Remove(existente);
                empleados.Add(emp);
            }
        }

        public bool Delete(string nss)
        {
            var emp = ((IEmpleadoRepository)this).Find(nss);
            if (emp == null) return false;
            empleados.Remove(emp);
            return true;
        }

        public void Actualizar(Empleado emp)
        {
            throw new NotImplementedException();
        }
    }
}


