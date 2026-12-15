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
        // Recurse into the smaller part and loop over the larger one.
        // This keeps the stack depth at O(log n), even in the worst case.
        while (low < high)
        {
            int pivotIndex = Partition(array, low, high);

            if (pivotIndex - low < high - pivotIndex)
            {
                QuickSortRecursive(array, low, pivotIndex - 1);
                low = pivotIndex + 1;
            }
            else
            {
                QuickSortRecursive(array, pivotIndex + 1, high);
                high = pivotIndex - 1;
            }
        }
    }

    private int Partition(T[] array, int low, int high)
    {
        // Use the middle element as pivot, so sorted input is not the worst case.
        int middle = low + (high - low) / 2;
        (array[middle], array[high]) = (array[high], array[middle]);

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