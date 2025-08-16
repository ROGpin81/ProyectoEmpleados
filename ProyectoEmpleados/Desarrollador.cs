using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoEmpleados
{
    public class Desarrollador : Empleado
    {
        // Propiedad adicional
        public string LenguajePrincipal { get; set; }

        // Constructor
        public Desarrollador(string nombre, int id, double salarioBase, string lenguajePrincipal)
            : base(nombre, id, salarioBase)
        {
            LenguajePrincipal = lenguajePrincipal;
        }

        // Implementación de métodos abstractos
        public override double CalcularSalarioAnual()
        {
            return SalarioBase * 12;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("=== DESARROLLADOR ===");
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Salario Base: {SalarioBase:C}");
            Console.WriteLine($"Lenguaje Principal: {LenguajePrincipal}");
            Console.WriteLine($"Salario Anual: {CalcularSalarioAnual():C}");
            Console.WriteLine("------------------------------");
        }
    }
}

