using PayrollSystem.Data;
using PayrollSystem.Models;
using PayrollSystem.Services;
using System;
using System.Diagnostics;
using System.Diagnostics;

namespace PayrollSystem
{
    class Program
    {
        static IEmpleadoService service = new EmpleadoService(new EmpleadoRepositoryMemoria());


        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            SeedSampleData();

            // Ejecutar prueba de rendimiento
            TestPerformance();

            MainMenu();
        }

        static void MainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Sistema de Nómina (Consola) ===");
                Console.WriteLine("1. Agregar empleado");
                Console.WriteLine("2. Listar empleados");
                Console.WriteLine("3. Actualizar empleado");
                Console.WriteLine("4. Eliminar empleado");
                Console.WriteLine("5. Generar reporte semanal (pantalla)");
                Console.WriteLine("6. Generar reporte semanal (archivo .txt)");
                Console.WriteLine("7. Buscar empleado por NSS");
                Console.WriteLine("8. Salir");
                Console.Write("Selecciona una opción: ");
                var opt = Console.ReadLine();

                switch (opt)
                {
                    case "1": AgregarEmpleado(); break;
                    case "2": ListarEmpleados(); break;
                    case "3": ActualizarEmpleado(); break;
                    case "4": EliminarEmpleado(); break;
                    case "5": Console.WriteLine(service.GenerarReporte(false)); Console.ReadLine(); break;
                    case "6": Console.WriteLine(service.GenerarReporte(true)); Console.ReadLine(); break;
                    case "7": BuscarEmpleado(); break;
                    case "8": return;
                    default: Console.WriteLine("Opción no válida."); Console.ReadLine(); break;
                }
            }
        }

       
        // Métodos de consola (UI)
        

        static void AgregarEmpleado()
        {
            Console.Clear();
            Console.WriteLine("=== Agregar Empleado ===");
            Console.WriteLine("Tipos:");
            Console.WriteLine("1. Asalariado");
            Console.WriteLine("2. Por Horas");
            Console.WriteLine("3. Por Comisión");
            Console.WriteLine("4. Asalariado + Comisión");
            Console.Write("Selecciona tipo: ");
            var tipo = Console.ReadLine();

            Console.Write("Primer nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("Apellido paterno: ");
            string apellido = Console.ReadLine();
            Console.Write("NSS: ");
            string nss = Console.ReadLine();

            try
            {
                Empleado emp = null;

                switch (tipo)
                {
                    case "1":
                        Console.Write("Salario semanal: ");
                        decimal salario = decimal.Parse(Console.ReadLine());
                        emp = new EmpleadoAsalariado
                        {
                            PrimerNombre = nombre,
                            ApellidoPaterno = apellido,
                            NumeroSeguroSocial = nss,
                            SalarioSemanal = salario
                        };
                        break;

                    case "2":
                        Console.Write("Sueldo por hora: ");
                        decimal sueldoHora = decimal.Parse(Console.ReadLine());
                        Console.Write("Horas trabajadas: ");
                        decimal horas = decimal.Parse(Console.ReadLine());
                        emp = new EmpleadoPorHoras
                        {
                            PrimerNombre = nombre,
                            ApellidoPaterno = apellido,
                            NumeroSeguroSocial = nss,
                            SueldoPorHora = sueldoHora,
                            HorasTrabajadas = horas
                        };
                        break;

                    case "3":
                        Console.Write("Ventas brutas: ");
                        decimal ventas = decimal.Parse(Console.ReadLine());
                        Console.Write("Tarifa comisión (ej. 0.06): ");
                        decimal tarifa = decimal.Parse(Console.ReadLine());
                        emp = new EmpleadoPorComision
                        {
                            PrimerNombre = nombre,
                            ApellidoPaterno = apellido,
                            NumeroSeguroSocial = nss,
                            VentasBrutas = ventas,
                            TarifaComision = tarifa
                        };
                        break;

                    case "4":
                        Console.Write("Ventas brutas: ");
                        decimal ventas2 = decimal.Parse(Console.ReadLine());
                        Console.Write("Tarifa comisión (ej. 0.05): ");
                        decimal tarifa2 = decimal.Parse(Console.ReadLine());
                        Console.Write("Salario base: ");
                        decimal salarioBase = decimal.Parse(Console.ReadLine());
                        emp = new EmpleadoAsalariadoPorComision
                        {
                            PrimerNombre = nombre,
                            ApellidoPaterno = apellido,
                            NumeroSeguroSocial = nss,
                            VentasBrutas = ventas2,
                            TarifaComision = tarifa2,
                            SalarioBase = salarioBase
                        };
                        break;

                    default:
                        Console.WriteLine("Tipo no válido.");
                        Console.ReadLine();
                        return;
                }

                service.AgregarEmpleado(emp);
                Console.WriteLine("Empleado agregado correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            Console.ReadLine();
        }

        static void ListarEmpleados()
        {
            Console.Clear();
            Console.WriteLine("=== Lista de Empleados ===");

            foreach (var e in service.ListarEmpleados())
                Console.WriteLine(e);

            Console.ReadLine();
        }

        static void ActualizarEmpleado()
        {
            Console.Clear();
            Console.WriteLine("=== Actualizar Empleado ===");
            Console.Write("Ingrese NSS del empleado: ");
            var nss = Console.ReadLine();

            var emp = service.BuscarEmpleado(nss);
            if (emp == null)
            {
                Console.WriteLine("Empleado no encontrado.");
                Console.ReadLine();
                return;
            }

            Console.WriteLine($"Editando: {emp}");

            Console.Write("Nuevo primer nombre (enter para mantener): ");
            string nuevoNombre = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoNombre)) emp.PrimerNombre = nuevoNombre;

            Console.Write("Nuevo apellido paterno (enter para mantener): ");
            string nuevoApellido = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoApellido)) emp.ApellidoPaterno = nuevoApellido;

            // Nota: Podrías extender aquí para actualizar salario, horas, ventas, etc.

            service.ActualizarEmpleado(emp);
            Console.WriteLine("Empleado actualizado correctamente.");
            Console.ReadLine();
        }

        static void EliminarEmpleado()
        {
            Console.Clear();
            Console.WriteLine("=== Eliminar Empleado ===");
            Console.Write("Ingrese NSS: ");
            var nss = Console.ReadLine();

            if (service.EliminarEmpleado(nss))
                Console.WriteLine("Empleado eliminado.");
            else
                Console.WriteLine("No encontrado.");

            Console.ReadLine();
        }

        static void BuscarEmpleado()
        {
            Console.Clear();
            Console.WriteLine("=== Buscar Empleado ===");
            Console.Write("Ingrese NSS: ");
            var nss = Console.ReadLine();

            var emp = service.BuscarEmpleado(nss);
            if (emp == null)
                Console.WriteLine("No encontrado.");
            else
            {
                Console.WriteLine(emp);
                Console.WriteLine(emp.ObtenerDetalleCalculo());
            }

            Console.ReadLine();
        }

        static void SeedSampleData()
        {
            service.AgregarEmpleado(new EmpleadoAsalariado
            {
                PrimerNombre = "Juan",
                ApellidoPaterno = "Pérez",
                NumeroSeguroSocial = "A001",
                SalarioSemanal = 500m

            });

            service.AgregarEmpleado(new EmpleadoPorHoras
            {
                PrimerNombre = "María",
                ApellidoPaterno = "López",
                NumeroSeguroSocial = "A002",
                SueldoPorHora = 10m,
                HorasTrabajadas = 45m
            });

            service.AgregarEmpleado(new EmpleadoPorComision
            {
                PrimerNombre = "Carlos",
                ApellidoPaterno = "Gómez",
                NumeroSeguroSocial = "A003",
                VentasBrutas = 2000m,
                TarifaComision = 0.06m
            });

            service.AgregarEmpleado(new EmpleadoAsalariadoPorComision
            {
                PrimerNombre = "Ana",
                ApellidoPaterno = "Martínez",
                NumeroSeguroSocial = "A004",
                VentasBrutas = 1500m,
                TarifaComision = 0.05m,
                SalarioBase = 300m
            });
        }



        static void TestPerformance()
        {
            Console.Clear();
            Console.WriteLine("=== Test de Rendimiento ===");

            var repo = new EmpleadoRepositoryMemoria();
            var service = new EmpleadoService(repo);

            // Agregar 1000 empleados de prueba
            for (int i = 0; i < 1000; i++)
            {
                service.AgregarEmpleado(new EmpleadoAsalariado
                {
                    PrimerNombre = "Empleado" + i,
                    ApellidoPaterno = "Test",
                    NumeroSeguroSocial = "NSS" + i,
                    SalarioSemanal = 500 + i
                });
            }

            // Medir tiempo
            var stopwatch = Stopwatch.StartNew();
            string reporte = service.GenerarReporte(false);
            stopwatch.Stop();

            Console.WriteLine($"Tiempo total: {stopwatch.ElapsedMilliseconds} ms");

            if (stopwatch.ElapsedMilliseconds <= 2000)
                Console.WriteLine("✅El sistema cumple con el requisito de rendimiento.");
            else
                Console.WriteLine("El sistema NO cumple con el requisito de rendimiento.");

            Console.ReadLine();
        }

    }
}
