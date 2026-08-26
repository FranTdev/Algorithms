namespace SortingAlgorithms.Core;

/// <summary>
/// Implements the HeapSort algorithm using a Binary Max-Heap.
/// </summary>
/// 
public class HeapSort<T> : ISortAlgorithm<T> where T : IComparable<T>
{
    public string Name => "HeapSort";

    public void Sort(T[] array)
    {
        if (array == null || array.Length <= 1) return;

        int n = array.Length;

        // 1. Construir el Max-Heap inicial
        for (int i = n / 2 - 1; i >= 0; i--)
        {
            Heapify(array, n, i);
        }

        // 2. Extraer el elemento mayor (raíz) y llevarlo al final uno por uno
        for (int i = n - 1; i > 0; i--)
        {
            (array[0], array[i]) = (array[i], array[0]);
            Heapify(array, i, 0);
        }
    }

    private void Heapify(T[] array, int size, int root)
    {
        int largest = root;
        int left = 2 * root + 1;
        int right = 2 * root + 2;

        if (left < size && array[left].CompareTo(array[largest]) > 0)
        {
            largest = left;
        }

        if (right < size && array[right].CompareTo(array[largest]) > 0)
        {
            largest = right;
        }

        if (largest != root)
        {
            (array[root], array[largest]) = (array[largest], array[root]);

            Heapify(array, size, largest);
        }
    }
}