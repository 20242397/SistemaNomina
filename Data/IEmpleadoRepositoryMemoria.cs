using PayrollSystem.Models;
using System.Collections.Generic;

namespace PayrollSystem.Data
{
    public interface IEmpleadoRepository
    {
        IEnumerable<Empleado> GetAll();
        Empleado Find(string nss);
        void Add(Empleado emp);
        void Update(Empleado emp);
        bool Delete(string nss);
        void Actualizar(Empleado emp);
    }
}
