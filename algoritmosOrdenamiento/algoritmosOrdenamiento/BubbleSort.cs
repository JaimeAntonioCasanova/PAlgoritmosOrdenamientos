using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algoritmosOrdenamiento
{
    public class BubbleSort
    {
        private int[] calificaciones;

        // Constructor que inicializa el arreglo con las calificaciones dadas
        public BubbleSort()
        {
            this.calificaciones = new int[] { 85, 70, 90, 75, 60, 95, 88, 76, 100, 65 };
        }

        // Método para ejecutar el algoritmo Bubble Sort
        public void OrdenarCalificaciones()
        {
            Console.WriteLine("=== ALGORITMO BUBBLE SORT ===");
            Console.WriteLine("Ordenando calificaciones finales de 10 estudiantes");
            Console.WriteLine();

            // Mostrar arreglo inicial
            Console.WriteLine("Arreglo inicial:");
            MostrarArreglo();
            Console.WriteLine();

            int n = calificaciones.Length;

            // Algoritmo Bubble Sort
            for (int i = 0; i < n - 1; i++)
            {
                Console.WriteLine($"--- PASADA {i + 1} ---");
                bool huboIntercambio = false;

                for (int j = 0; j < n - i - 1; j++)
                {
                    // Comparar elementos adyacentes
                    if (calificaciones[j] > calificaciones[j + 1])
                    {
                        // Intercambiar si están en orden incorrecto
                        int temp = calificaciones[j];
                        calificaciones[j] = calificaciones[j + 1];
                        calificaciones[j + 1] = temp;
                        huboIntercambio = true;

                        Console.WriteLine($"  Intercambio: {calificaciones[j + 1]} <-> {calificaciones[j]}");
                    }
                }

                // Mostrar el estado del arreglo después de cada pasada
                Console.Write($"  Arreglo después de la pasada {i + 1}: ");
                MostrarArreglo();

                // Si no hubo intercambios, el arreglo ya está ordenado
                if (!huboIntercambio)
                {
                    Console.WriteLine("  No hubo más intercambios. El arreglo ya está ordenado.");
                    break;
                }
                Console.WriteLine();
            }

            Console.WriteLine("\n=== RESULTADO FINAL ===");
            Console.Write("Calificaciones ordenadas (menor a mayor): ");
            MostrarArreglo();
            Console.WriteLine("Las calificaciones han sido ordenadas exitosamente.");
        }

        // Método auxiliar para mostrar el arreglo
        private void MostrarArreglo()
        {
            Console.Write("[");
            for (int i = 0; i < calificaciones.Length; i++)
            {
                Console.Write(calificaciones[i]);
                if (i < calificaciones.Length - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine("]");
        }

        // Método para obtener las calificaciones ordenadas
        public int[] GetCalificaciones()
        {
            return (int[])calificaciones.Clone();
        }

        // Método para reiniciar el arreglo a su estado original
        public void Reiniciar()
        {
            this.calificaciones = new int[] { 85, 70, 90, 75, 60, 95, 88, 76, 100, 65 };
        }

        // Método principal para ejecutar el ejercicio
        public void Ejecutar()
        {
            Reiniciar(); // Asegurar que empezamos con el arreglo original
            OrdenarCalificaciones();
        }
    }
}
