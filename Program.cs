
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