using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoEmpleados
{
    public class Contador : Empleado
    {
        // Propiedades adicionales
        public int HorasExtras { get; set; }
        public double PagoPorHoraExtra { get; set; }

        // Constructor
        public Contador(string nombre, int id, double salarioBase, int horasExtras, double pagoPorHoraExtra)
            : base(nombre, id, salarioBase)
        {
            HorasExtras = horasExtras;
            PagoPorHoraExtra = pagoPorHoraExtra;
        }

        // Implementación de métodos abstractos
        public override double CalcularSalarioAnual()
        {
            return (SalarioBase * 12) + (HorasExtras * PagoPorHoraExtra);
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("=== CONTADOR ===");
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Salario Base: {SalarioBase:C}");
            Console.WriteLine($"Horas Extras: {HorasExtras}");
            Console.WriteLine($"Pago por Hora Extra: {PagoPorHoraExtra:C}");
            Console.WriteLine($"Salario Anual: {CalcularSalarioAnual():C}");
            Console.WriteLine("------------------------------");
        }
    }
}

