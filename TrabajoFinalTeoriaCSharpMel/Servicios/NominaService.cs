using NominaConsole.Models;
using NominaConsole.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NominaConsole.Services
{
    public class NominaService
    {
        private readonly EmpleadoRepository _empleadoRepo = new EmpleadoRepository();
        private readonly NominaRepository _nominaRepo = new NominaRepository();

        private const decimal AFP_RATE = 0.0287M;  // 2.87%
        private const decimal ARS_RATE = 0.0304M;  // 3.04%

        private decimal CalcularISR(decimal bruto)
        {
            if (bruto <= 34595M) return 0M;
            if (bruto <= 52000M) return bruto * 0.15M;
            return bruto * 0.20M;
        }

        public Nomina CalcularNomina(int empleadoId, int mes, int anio, bool aplicarISR)
        {
            var emp = _empleadoRepo.GetById(empleadoId);
            if (emp == null)
                throw new ArgumentException("Empleado no encontrado.");

            // Sueldo base MENSUAL
            decimal bruto = emp.SalarioBase;

            decimal afp = Math.Round(bruto * AFP_RATE, 2);
            decimal ars = Math.Round(bruto * ARS_RATE, 2);
            decimal isr = aplicarISR ? Math.Round(CalcularISR(bruto), 2) : 0M;

            decimal neto = Math.Round(bruto - (afp + ars + isr), 2);

            var nom = new Nomina
            {
                EmpleadoId = empleadoId,
                Mes = mes,
                Anio = anio,
                SalarioBruto = bruto,
                AFP = afp,
                ARS = ars,
                ISR = isr,
                SalarioNeto = neto,
                FechaRegistro = DateTime.Now
            };

            nom.Id = _nominaRepo.Add(nom);
            return nom;
        }

        public IEnumerable<Nomina> ObtenerNominasPeriodo(int mes, int anio)
        {
            return _nominaRepo.GetAll()
                .Where(n => n.Mes == mes && n.Anio == anio)
                .OrderBy(n => n.EmpleadoId);
        }

        public IEnumerable<Empleado> ObtenerEmpleados()
        {
            return _empleadoRepo.GetAll();
        }
    }
}
