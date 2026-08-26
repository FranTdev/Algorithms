namespace SortingAlgorithms.Core;

/// <summary>
/// Implements the QuickSort algorithm using Lomuto's partition
/// </summary>
/// 

public class QuickSort<T>: ISortAlgorithm<T> where T : IComparable<T>
{
    public string Name => "QuickSort";

    public void Sort(T[] array)
    {
        if (array == null || array.Length <= 1) return;

        QuickSortRecursive(array, 0, array.Length - 1);
    }

    private void QuickSortRecursive(T[] array, int low, int high)
    {
        if (low < high)
        {
            int pivotIndex = Partition(array, low, high);

            QuickSortRecursive(array, low, pivotIndex - 1);

            QuickSortRecursive(array, pivotIndex + 1, high);
        }
    }

    private int Partition(T[] array, int low, int high)
    {
        T pivot = array[high];
        int i = low - 1;

        for (int j = low; j < high; j++)
        {
            if (array[j].CompareTo(pivot) <= 0)
            {
                i++;

                (array[i], array[j]) = (array[j], array[i]);
            }
        }

        (array[i + 1], array[high]) = (array[high], array[i + 1]);

        return i + 1;
    }
}