using NominaConsole.Models;
using NominaConsole.Repositories;
using NominaConsole.Services;
using System;
using System.Globalization;

namespace NominaConsole
{
    class Program
    {
        static EmpleadoRepository empleadoRepo = new EmpleadoRepository();
        static NominaService nominaService = new NominaService();

        static void Main(string[] args)
        {
            Console.Title = "Servicios Corporativos Caribe SRL - Prototipo de Sistema de nómina";
            ShowMenu();
        }

        static void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
                Console.WriteLine("1. Agregar empleado");
                Console.WriteLine("2. Editar empleado");
                Console.WriteLine("3. Eliminar empleado");
                Console.WriteLine("4. Listar empleados");
                Console.WriteLine("5. Calcular nómina (mes actual)");
                Console.WriteLine("6. Generar reporte mensual");
                Console.WriteLine("7. Salir");
                Console.Write("Opción: ");
                var opt = Console.ReadLine();
                Console.WriteLine();

                switch (opt)
                {
                    case "1": AddEmpleado(); break;
                    case "2": EditEmpleado(); break;
                    case "3": DeleteEmpleado(); break;
                    case "4": ListEmpleados(); break;
                    case "5": CalcularNominaMenu(); break;
                    case "6": ReporteMensualMenu(); break;
                    case "7": return;
                    default: Console.WriteLine("Opción inválida."); break;
                }
            }
        }

        static void AddEmpleado()
        {
            Console.WriteLine(">> Agregar empleado");
            var e = new Empleado();
            Console.Write("Código: "); e.Codigo = Console.ReadLine();
            Console.Write("Nombre: "); e.Nombre = Console.ReadLine();
            Console.Write("Departamento: "); e.Departamento = Console.ReadLine();
            Console.Write("Salario base: "); e.SalarioBase = ReadDecimal();

            if (string.IsNullOrWhiteSpace(e.Codigo) || string.IsNullOrWhiteSpace(e.Nombre))
            {
                Console.WriteLine("Código y nombre son obligatorios.");
                return;
            }
            if (e.SalarioBase < 0)
            {
                Console.WriteLine("Salario no puede ser negativo.");
                return;
            }

            var id = empleadoRepo.Add(e);
            Console.WriteLine(id > 0 ? $"Empleado agregado con Id {id}" : "Error al agregar empleado (¿código duplicado?).");
        }

        static void EditEmpleado()
        {
            Console.Write("Id del empleado a editar: ");
            var id = ReadInt();
            var e = empleadoRepo.GetById(id);
            if (e == null) { Console.WriteLine("Empleado no encontrado."); return; }

            Console.Write($"Código ({e.Codigo}): ");
            var codigo = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(codigo)) e.Codigo = codigo;
            Console.Write($"Nombre ({e.Nombre}): ");
            var nombre = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(nombre)) e.Nombre = nombre;
            Console.Write($"Departamento ({e.Departamento}): ");
            var depto = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(depto)) e.Departamento = depto;
            Console.Write($"Salario base ({e.SalarioBase}): ");
            var salarioInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(salarioInput) && decimal.TryParse(salarioInput, out var sal)) e.SalarioBase = sal;

            var ok = empleadoRepo.Update(e);
            Console.WriteLine(ok ? "Empleado actualizado." : "Error al actualizar.");
        }

        static void DeleteEmpleado()
        {
            Console.Write("Id del empleado a eliminar: ");
            var id = ReadInt();
            var ok = empleadoRepo.Delete(id);
            Console.WriteLine(ok ? "Empleado eliminado." : "No se encontró o error.");
        }

        static void ListEmpleados()
        {
            Console.WriteLine(">> Empleados");
            foreach (var e in empleadoRepo.GetAll())
            {
                Console.WriteLine(e.ToString());
            }
        }

        static void CalcularNominaMenu()
        {
            Console.WriteLine(">> Calcular nómina");
            Console.Write("Id del empleado: ");
            var id = ReadInt();
            Console.Write("Mes (1-12, ENTER = mes actual): ");
            var mesInput = Console.ReadLine();
            int mes = string.IsNullOrWhiteSpace(mesInput) ? DateTime.Now.Month : int.Parse(mesInput);
            Console.Write("Año (ENTER = año actual): ");
            var anioInput = Console.ReadLine();
            int anio = string.IsNullOrWhiteSpace(anioInput) ? DateTime.Now.Year : int.Parse(anioInput);
            Console.Write("Aplicar ISR? (s/n): ");
            var isr = Console.ReadLine().Trim().ToLower() == "s";

            try
            {
                var nom = nominaService.CalcularNomina(id, mes, anio, isr);
                Console.WriteLine("Nómina registrada:");
                Console.WriteLine($"EmpleadoId: {nom.EmpleadoId} - Periodo: {nom.Mes}/{nom.Anio}");
                Console.WriteLine($"Bruto: {nom.SalarioBruto:C} - AFP: {nom.AFP:C} - ARS: {nom.ARS:C} - ISR: {nom.ISR:C} - Neto: {nom.SalarioNeto:C}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        static void ReporteMensualMenu()
        {
            Console.WriteLine(">> Reporte mensual");
            Console.Write("Mes (1-12, ENTER = mes actual): ");
            var mesInput = Console.ReadLine();
            int mes = string.IsNullOrWhiteSpace(mesInput) ? DateTime.Now.Month : int.Parse(mesInput);
            Console.Write("Año (ENTER = año actual): ");
            var anioInput = Console.ReadLine();
            int anio = string.IsNullOrWhiteSpace(anioInput) ? DateTime.Now.Year : int.Parse(anioInput);

            var items = nominaService.ObtenerNominasPeriodo(mes, anio);
            decimal totalPagado = 0M;
            Console.WriteLine($"\nReporte nómina {mes}/{anio}");
            Console.WriteLine("EmpleadoId | Bruto | AFP | ARS | ISR | Neto");
            foreach (var n in items)
            {
                Console.WriteLine($"{n.EmpleadoId} | {n.SalarioBruto:C} | {n.AFP:C} | {n.ARS:C} | {n.ISR:C} | {n.SalarioNeto:C}");
                totalPagado += n.SalarioNeto;
            }
            Console.WriteLine($"\nTotal pagado por la empresa: {totalPagado:C}");
        }

        // Helpers
        static int ReadInt()
        {
            while (true)
            {
                var s = Console.ReadLine();
                if (int.TryParse(s, out int v)) return v;
                Console.Write("Valor inválido. Inténtalo otra vez: ");
            }
        }
        static decimal ReadDecimal()
        {
            while (true)
            {
                var s = Console.ReadLine();
                if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal v)) return v;
                if (decimal.TryParse(s, out v)) return v;
                Console.Write("Valor inválido. Inténtalo otra vez: ");
            }
        }
    }
}
