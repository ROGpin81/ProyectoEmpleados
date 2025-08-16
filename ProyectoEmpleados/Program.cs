using ProyectoEmpleados;

class Program
{
    static void Main()
    {
        // Instancias de cada clase concreta
        Gerente gerente = new Gerente("Roger Pineda", 1, 50000, 100000);
        Desarrollador dev = new Desarrollador("Carlos Pérez", 2, 40000, "C#");
        Contador contador = new Contador("María Gómez", 3, 35000, 120, 200);

        // Mostrar información de cada empleado
        gerente.MostrarInformacion();
        dev.MostrarInformacion();
        contador.MostrarInformacion();

        Console.WriteLine("=== Fin del Programa ===");
    }
}
