namespace EspacioEmpleado
{
    public enum Cargos
    {
        Auxiliar,
        Administrativo,
        Ingeniero,
        Especialista,
        Investigador
    }
    public class Empleado
    {
        public string Nombre {get; set;}
        public string Apellido {get;set;}
        public DateTime FechaNac{get;set;}
        public char EstadoCivil{get;set;}
        public DateTime FechaIngEmpresa{get;set;}
        public double SueldoBasico{get;set;}
        public Cargos Cargo{get;set;}
    }
}