using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algoritmosOrdenamiento
{
    public class InsertionSort
    {
        private int[] tiemposLlegada;

        // Constructor que inicializa el arreglo con los tiempos dados
        public InsertionSort()
        {
            this.tiemposLlegada = new int[] { 58, 54, 60, 52, 57, 56, 59 };
        }

        // Método para ejecutar el algoritmo Insertion Sort
        public void RegistrarLlegadas()
        {
            Console.WriteLine("=== ALGORITMO INSERTION SORT ===");
            Console.WriteLine("Registro de tiempos de llegada en carrera universitaria");
            Console.WriteLine("Los corredores van llegando y sus tiempos se insertan en orden");
            Console.WriteLine();

            int n = tiemposLlegada.Length;
            int[] listaOrdenada = new int[n];

            Console.WriteLine("Secuencia de llegadas de los corredores:");
            MostrarSecuenciaLlegadas();
            Console.WriteLine();

            // El primer corredor establece la base de la lista ordenada
            listaOrdenada[0] = tiemposLlegada[0];
            Console.WriteLine($"CORREDOR 1 llega con tiempo: {tiemposLlegada[0]} segundos");
            Console.WriteLine("Lista ordenada inicial: ");
            MostrarListaOrdenada(listaOrdenada, 1);
            Console.WriteLine();

            // Algoritmo Insertion Sort
            for (int i = 1; i < n; i++)
            {
                int tiempoActual = tiemposLlegada[i];
                Console.WriteLine($"--- CORREDOR {i + 1} LLEGA ---");
                Console.WriteLine($"Nuevo tiempo registrado: {tiempoActual} segundos");
                Console.WriteLine("Insertando en la posicion correcta...");

                int j = i - 1;
                Console.WriteLine($"  Comparando con tiempos ya registrados:");

                // Mover elementos mayores hacia la derecha
                while (j >= 0 && listaOrdenada[j] > tiempoActual)
                {
                    Console.WriteLine($"    {listaOrdenada[j]} > {tiempoActual} : moviendo {listaOrdenada[j]} una posicion a la derecha");
                    listaOrdenada[j + 1] = listaOrdenada[j];
                    j--;
                }

                // Insertar el elemento en su posicion correcta
                listaOrdenada[j + 1] = tiempoActual;

                if (j >= 0)
                {
                    Console.WriteLine($"    {listaOrdenada[j]} <= {tiempoActual} : posicion encontrada");
                }
                else
                {
                    Console.WriteLine($"    Llegamos al inicio: {tiempoActual} es el menor tiempo hasta ahora");
                }

                Console.WriteLine($"  INSERCION: {tiempoActual} segundos insertado en la posicion {j + 1}");

                // Mostrar el estado actual de la lista ordenada
                Console.WriteLine($"  Lista ordenada después de {i + 1} corredores: ");
                MostrarListaOrdenada(listaOrdenada, i + 1);
                Console.WriteLine();
            }

            // Copiar resultado final al arreglo principal
            tiemposLlegada = (int[])listaOrdenada.Clone();

            Console.WriteLine("=== RESULTADO FINAL ===");
            Console.WriteLine("Clasificacion final de la carrera (mejor a peor tiempo):");
            MostrarClasificacionFinal();
            Console.WriteLine("Los tiempos han sido registrados y ordenados exitosamente.");
        }

        // Método auxiliar para mostrar la secuencia original de llegadas
        private void MostrarSecuenciaLlegadas()
        {
            Console.Write("Orden de llegada: ");
            for (int i = 0; i < tiemposLlegada.Length; i++)
            {
                Console.Write($"Corredor {i + 1} ({tiemposLlegada[i]}s)");
                if (i < tiemposLlegada.Length - 1)
                {
                    Console.Write(" -> ");
                }
            }
            Console.WriteLine();
        }

        // Método auxiliar para mostrar la lista ordenada parcial
        private void MostrarListaOrdenada(int[] lista, int elementos)
        {
            Console.Write("    [");
            for (int i = 0; i < elementos; i++)
            {
                Console.Write($"{lista[i]}s");
                if (i < elementos - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine("]");
        }

        // Método auxiliar para mostrar la clasificación final con posiciones
        private void MostrarClasificacionFinal()
        {
            Console.WriteLine("  Pos. | Tiempo");
            Console.WriteLine("  -----|--------");
            for (int i = 0; i < tiemposLlegada.Length; i++)
            {
                Console.WriteLine($"   {i + 1}°  | {tiemposLlegada[i]} segundos");
            }
        }

        // Método para obtener los tiempos ordenados
        public int[] GetTiempos()
        {
            return (int[])tiemposLlegada.Clone();
        }

        // Método para reiniciar el arreglo a su estado original
        public void Reiniciar()
        {
            this.tiemposLlegada = new int[] { 58, 54, 60, 52, 57, 56, 59 };
        }

        // Método principal para ejecutar el ejercicio
        public void Ejecutar()
        {
            Reiniciar(); // Asegurar que empezamos con el arreglo original
            RegistrarLlegadas();
        }
    }
}
