using System;

namespace NominaConsole.Models
{
    public class Nomina
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }
        public int Mes { get; set; }
        public int Anio { get; set; }

        public decimal SalarioBruto { get; set; }
        public decimal AFP { get; set; }
        public decimal ARS { get; set; }
        public decimal ISR { get; set; }
        public decimal SalarioNeto { get; set; }

        public DateTime FechaRegistro { get; set; }
    }
}
