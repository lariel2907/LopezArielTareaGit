using System;
using System.Collections.Generic;
using System.Linq;

class Tarea
{
    public string Nombre { get; set; } = string.Empty;
    public int Prioridad { get; set; } // 1 = Alta, 2 = Media, 3 = Baja
    public bool EstaHecha { get; set; }
}

class Program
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
}