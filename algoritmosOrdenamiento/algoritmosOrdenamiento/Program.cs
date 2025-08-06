using algoritmosOrdenamiento;
class Program
{
    static void Main(string[] args)
    {
        bool continuar = true;

        while (continuar)
        {
            MostrarMenu();
            string opcion = Console.ReadLine();
            Console.WriteLine();

            switch (opcion)
            {
                case "1":
                    EjecutarBubbleSort();
                    break;
                case "2":
                    EjecutarSelectionSort();
                    break;
                case "3":
                    EjecutarInsertionSort();
                    break;
                case "4":
                    continuar = false;
                    Console.WriteLine("Gracias por usar el programa de algoritmos de ordenamiento.");
                    Console.WriteLine("Presiona cualquier tecla para salir...");
                    Console.ReadKey();
                    break;
                default:
                    Console.WriteLine("Opcion no valida. Por favor, selecciona una opcion del 1 al 4.");
                    Console.WriteLine("Presiona cualquier tecla para continuar...");
                    Console.ReadKey();
                    break;
            }

            if (continuar && (opcion == "1" || opcion == "2" || opcion == "3"))
            {
                Console.WriteLine("\nPresiona cualquier tecla para volver al menu principal...");
                Console.ReadKey();
            }

            Console.Clear();
        }
    }

    static void MostrarMenu()
    {
        Console.WriteLine("======================================================");
        Console.WriteLine("         ALGORITMOS DE ORDENAMIENTO EN C#");
        Console.WriteLine("======================================================");
        Console.WriteLine();
        Console.WriteLine("Selecciona el ejercicio que deseas ejecutar:\n");
        Console.WriteLine("1. Bubble Sort - Ordenar calificaciones finales \n");
        Console.WriteLine("2. Selection Sort - Ordenar inventario por precio\n");
        Console.WriteLine("3. Insertion Sort - Ordenar lista de llegadas\n");
        Console.WriteLine("4. Salir del programa\n");
        Console.WriteLine("======================================================");
        Console.Write("Ingresa tu opcion (1-4): ");
    }

    static void EjecutarBubbleSort()
    {
        Console.WriteLine("Has seleccionado: BUBBLE SORT - Ordenar calificaciones finales");
        Console.WriteLine("======================================================");
        Console.WriteLine();

        try
        {
            BubbleSort ejercicio1 = new BubbleSort();
            ejercicio1.Ejecutar();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al ejecutar Bubble Sort: {ex.Message}");
        }
    }

    static void EjecutarSelectionSort()
    {
        Console.WriteLine("Has seleccionado: SELECTION SORT - Ordenar inventario por precio");
        Console.WriteLine("======================================================");
        Console.WriteLine();

        try
        {
            SelectionSort ejercicio2 = new SelectionSort();
            ejercicio2.Ejecutar();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al ejecutar Selection Sort: {ex.Message}");
        }
    }

    static void EjecutarInsertionSort()
    {
        Console.WriteLine("Has seleccionado: INSERTION SORT - Ordenar lista de llegadas");
        Console.WriteLine("======================================================");
        Console.WriteLine();

        try
        {
            InsertionSort ejercicio3 = new InsertionSort();
            ejercicio3.Ejecutar();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al ejecutar Insertion Sort: {ex.Message}");
        }
    }
}