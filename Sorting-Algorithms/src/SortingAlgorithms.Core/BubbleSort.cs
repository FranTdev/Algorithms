namespace SortingAlgorithms.Core;

/// <summary>
/// Implements the Bubble Sort algorithm
/// </summary>

public class BubbleSort<T> : ISortAlgorithm<T> where T : IComparable<T>
{
    public string Name => "Bubble Sort";

    public void Sort(T[] array)
    {
        // Guard clause: Si el array es nulo o tiene 0 u 1 elemento, ya esta ordenado.
        if (array ==  null || array.Length <= 1) return;

        int n = array.Length;

        for (int i = 0; i < n - 1; i++)
        {
            bool swapped = false; // Optimizacion: Detecta si ya quedo ordenado antes de tiempo

            for (int j = 0; j < n - i - 1; j++)
            {
                // Si el numero a comparar es menor que j entonces devuelve 1 y se cambian de lugar.
                if (array[j].CompareTo(array[j + 1]) > 0)
                {
                    (array[j], array[j + 1]) = (array[j + 1], array[j]);
                    swapped = true;
                }
            }

            if (!swapped) break;
        }
    }
}