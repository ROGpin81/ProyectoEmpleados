namespace ProyectoEmpleados
{
    // Clase abstracta (plantilla)
    public abstract class Empleado
    {
        // Propiedades comunes
        public string Nombre { get; set; }
        public int ID { get; set; }
        public double SalarioBase { get; set; }

        // Constructor
        public Empleado(string nombre, int id, double salarioBase)
        {
            Nombre = nombre;
            ID = id;
            SalarioBase = salarioBase;
        }

        // Métodos abstractos
        public abstract double CalcularSalarioAnual();
        public abstract void MostrarInformacion();
    }
}

