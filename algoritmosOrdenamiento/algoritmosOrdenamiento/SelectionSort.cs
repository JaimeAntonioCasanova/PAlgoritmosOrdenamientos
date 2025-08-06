using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algoritmosOrdenamiento
{
    public class SelectionSort
    {
        private int[] precios;

        // Constructor que inicializa el arreglo con los precios dados
        public SelectionSort()
        {
            this.precios = new int[] { 250, 120, 75, 300, 100, 180, 90, 220 };
        }

        // Método para ejecutar el algoritmo Selection Sort
        public void OrdenarInventario()
        {
            Console.WriteLine("=== ALGORITMO SELECTION SORT ===");
            Console.WriteLine("Ordenando inventario de productos por precio (RD$)");
            Console.WriteLine();

            // Mostrar arreglo inicial
            Console.WriteLine("Precios iniciales del inventario:");
            MostrarArreglo();
            Console.WriteLine();

            int n = precios.Length;

            // Algoritmo Selection Sort
            for (int i = 0; i < n - 1; i++)
            {
                Console.WriteLine($"--- ITERACION {i + 1} ---");
                Console.WriteLine($"Buscando el precio mínimo desde la posicion {i}");

                // Encontrar el índice del elemento mínimo
                int indiceMinimo = i;
                int valorMinimo = precios[i];

                Console.WriteLine($"  Valor inicial a comparar: RD${valorMinimo} (posicion {i})");

                for (int j = i + 1; j < n; j++)
                {
                    Console.Write($"  Comparando con RD${precios[j]} (posicion {j}): ");

                    if (precios[j] < precios[indiceMinimo])
                    {
                        indiceMinimo = j;
                        valorMinimo = precios[j];
                        Console.WriteLine("NUEVO MINIMO encontrado");
                    }
                    else
                    {
                        Console.WriteLine("no es menor");
                    }
                }

                Console.WriteLine($"\n  MINIMO SELECCIONADO: RD${precios[indiceMinimo]} en el indice {indiceMinimo}");

                // Intercambiar si es necesario
                if (indiceMinimo != i)
                {
                    int temp = precios[i];
                    precios[i] = precios[indiceMinimo];
                    precios[indiceMinimo] = temp;

                    Console.WriteLine($"  INTERCAMBIO: posicion {i} (RD${precios[i]}) <-> posicion {indiceMinimo} (RD${precios[indiceMinimo]})");
                }
                else
                {
                    Console.WriteLine("  No se requiere intercambio (ya está en la posicion correcta)");
                }

                // Mostrar el estado del arreglo después de cada iteración
                Console.Write($"  Arreglo después de la iteración {i + 1}: ");
                MostrarArregloConMarcador(i);
                Console.WriteLine();
            }

            Console.WriteLine("=== RESULTADO FINAL ===");
            Console.Write("Inventario ordenado por precio (menor a mayor): ");
            MostrarArreglo();
            Console.WriteLine("El inventario ha sido ordenado exitosamente por precio.");
        }

        // Método auxiliar para mostrar el arreglo
        private void MostrarArreglo()
        {
            Console.Write("[");
            for (int i = 0; i < precios.Length; i++)
            {
                Console.Write($"RD${precios[i]}");
                if (i < precios.Length - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine("]");
        }

        // Método auxiliar para mostrar el arreglo con marcador de posiciones ordenadas
        private void MostrarArregloConMarcador(int posicionOrdenada)
        {
            Console.Write("[");
            for (int i = 0; i < precios.Length; i++)
            {
                if (i <= posicionOrdenada)
                {
                    Console.Write($"*RD${precios[i]}*"); // Marcar elementos ya ordenados
                }
                else
                {
                    Console.Write($"RD${precios[i]}");
                }

                if (i < precios.Length - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine("]");
            Console.WriteLine("  (* = elementos ya ordenados en su posicion final)");
        }

        // Método para obtener los precios ordenados
        public int[] GetPrecios()
        {
            return (int[])precios.Clone();
        }

        // Método para reiniciar el arreglo a su estado original
        public void Reiniciar()
        {
            this.precios = new int[] { 250, 120, 75, 300, 100, 180, 90, 220 };
        }

        // Método principal para ejecutar el ejercicio
        public void Ejecutar()
        {
            Reiniciar(); // Asegurar que empezamos con el arreglo original
            OrdenarInventario();
        }
    }
}
