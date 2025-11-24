namespace NominaConsole.Models
{
    public class Empleado
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Departamento { get; set; }
        public decimal SalarioBase { get; set; }

        public override string ToString()
        {
            return $"Id: {Id} | Código: {Codigo} | Nombre: {Nombre} | Departamento: {Departamento} | Salario: {SalarioBase:C}";
        }
    }
}


