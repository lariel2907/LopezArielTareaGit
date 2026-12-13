using System;
using System.Collections.Generic;
using System.Linq;

public class Tarea
{
    public string Nombre { get; set; } = string.Empty;
    public int Prioridad { get; set; } // 1 = Alta, 2 = Media, 3 = Baja
    public bool EstaHecha { get; set; }
}

 public class Program
{
    
    static List<Tarea> tareas = new List<Tarea>();
    

    static void Main()
    {
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n--- GESTOR DE TAREAS ---");
            Console.WriteLine("1. Agregar tarea");
            Console.WriteLine("2. Listar tareas");
            Console.WriteLine("3. Marcar como hecha");
            Console.WriteLine("4. Eliminar tarea");
            Console.WriteLine("5. Salir");
            Console.Write("Elija una opción: ");

            string? opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    AgregarTarea();
                    break;
                case "2":
                    ListarTareas();
                    break;
                case "3":
                    MarcarComoHecha();
                    break;
                case "4":
                    EliminarTarea();
                    break;
                case "5":
                    salir = true;
                    Console.WriteLine("Programa finalizado.");
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }
    }

    public static void AgregarTarea()
    {
        Console.Write("Nombre de la tarea: ");
        string nombre = (Console.ReadLine() ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(nombre))
        {
            Console.WriteLine("El nombre de la tarea no puede estar vacío.");
            return;
        }

        Console.Write("Prioridad (1 = Alta, 2 = Media, 3 = Baja): ");
        if (!int.TryParse(Console.ReadLine(), out int prioridad) || prioridad < 1 || prioridad > 3)
        {
            Console.WriteLine("Prioridad no válida. Ingrese un valor del 1 al 3.");
            return;
        }

        tareas.Add(new Tarea
        {
            Nombre = nombre,
            Prioridad = prioridad,
            EstaHecha = false
        });

        Console.WriteLine("Tarea agregada con éxito.");
    }


    static void ListarTareas()
    {
        if (tareas.Count == 0)
        {
            Console.WriteLine("No hay tareas registradas.");
            return;
        }

        var tareasOrdenadas = tareas.OrderBy(t => t.Prioridad).ToList();

        Console.WriteLine("\n--- TAREAS ORDENADAS POR PRIORIDAD ---");
        for (int i = 0; i < tareasOrdenadas.Count; i++)
        {
            string estado = tareasOrdenadas[i].EstaHecha ? "[HECHA]" : "[PENDIENTE]";
            Console.WriteLine($"{i + 1}. {estado} [Prioridad {tareasOrdenadas[i].Prioridad}] {tareasOrdenadas[i].Nombre}");
        }
    }
    static void MarcarComoHecha()
    {
        if (tareas.Count == 0)
        {
            Console.WriteLine("No hay tareas para marcar como hechas.");
            return;
        }

        ListarTareas();
        Console.Write("Número de la tarea a marcar como hecha: ");

        if (!int.TryParse(Console.ReadLine(), out int indice) || indice < 1 || indice > tareas.Count)
        {
            Console.WriteLine("Número de tarea no válido.");
            return;
        }

        var tareasOrdenadas = tareas.OrderBy(t => t.Prioridad).ToList();
        tareasOrdenadas[indice - 1].EstaHecha = true;

        Console.WriteLine("Tarea marcada como hecha.");
    }
    static void EliminarTarea()
    {
        if (tareas.Count == 0)
        {
            Console.WriteLine("No hay tareas para eliminar.");
            return;
        }

        ListarTareas();
        Console.Write("Número de la tarea a eliminar: ");

        if (!int.TryParse(Console.ReadLine(), out int indice) || indice < 1 || indice > tareas.Count)
        {
            Console.WriteLine("Número de tarea no válido.");
            return;
        }

        var tareasOrdenadas = tareas.OrderBy(t => t.Prioridad).ToList();
        Tarea tareaAEliminar = tareasOrdenadas[indice - 1];
        tareas.Remove(tareaAEliminar);

        Console.WriteLine("Tarea eliminada correctamente.");
    }

}

