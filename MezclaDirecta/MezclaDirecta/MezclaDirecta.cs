using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MezclaDirecta
{
    internal class MezclaDirecta
    {
        // Método público que inicia el ordenamiento
        public static void MergeSort(int[] arreglo)
        {
            if (arreglo == null || arreglo.Length <= 1)
                return;

            MergeSortRecursive(arreglo, 0, arreglo.Length - 1);
        }

        // Método Recursivo (Fase de División)
        private static void MergeSortRecursive(int[] arreglo, int inicio, int fin)
        {
            if (inicio < fin)
            {
                int mitad = (inicio + fin) / 2;

                // División y Ordenamiento de las dos mitades
                MergeSortRecursive(arreglo, inicio, mitad);
                MergeSortRecursive(arreglo, mitad + 1, fin);

                // Mezcla las dos mitades ordenadas
                Merge(arreglo, inicio, mitad, fin);
            }
        }

        // Método de Mezcla (Fase de Mezcla Directa)
        private static void Merge(int[] array, int inicio, int mitad, int fin)
        {
            int n1 = mitad - inicio + 1; // Tamaño del segmento izquierdo (L)
            int n2 = fin - mitad;        // Tamaño del segmento derecho (R)

            // Arrays temporales para almacenar las dos mitades
            int[] L = new int[n1];
            int[] R = new int[n2];

            // Copiar datos
            Array.Copy(array, inicio, L, 0, n1);
            Array.Copy(array, mitad + 1, R, 0, n2);

            int iL = 0;
            int iR = 0;
            int k = inicio; // Índice para el array original

            // Comparar y Reintegrar
            while (iL < n1 && iR < n2)
            {
                if (L[iL] <= R[iR])
                {
                    array[k] = L[iL];
                    iL++;
                }
                else
                {
                    array[k] = R[iR];
                    iR++;
                }
                k++;
            }

            // Copiar restantes de L
            while (iL < n1)
            {
                array[k] = L[iL];
                iL++;
                k++;
            }

            // Copiar restantes de R
            while (iR < n2)
            {
                array[k] = R[iR];
                iR++;
                k++;
            }
        }
    }
}
