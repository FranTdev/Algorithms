namespace SortingAlgorithms.Core;

/// <summary>
/// Implements the MergeSort algorithm using Divide and Conquer
/// </summary>

public class MergeSort<T> : ISortAlgorithm<T> where T: IComparable<T>
{
    public string Name => "MergeSort";

    public void Sort(T[] array)
    {
        if (array == null || array.Length <= 1) return;

        MergeSortRecursive(array, 0, array.Length - 1);
    }

    public void MergeSortRecursive(T[] array, int left, int right)
    {
        if (left < right)
        {
            int middle = left + (right - left) / 2; // Evita desbordamiento de memoria

            MergeSortRecursive(array, left, middle);
            MergeSortRecursive(array, middle + 1, right);

            Merge(array, left, middle, right);
        }
    }

    private void Merge(T[] array, int left, int middle, int right)
    {
        int leftSize = middle - left + 1;
        int rightSize = right - middle;

        T[] leftArray =  new T[leftSize];
        T[] rightArray = new T[rightSize];

        Array.Copy(array, left, leftArray, 0, leftSize);
        Array.Copy(array, middle + 1, rightArray, 0, rightSize);

        int i = 0, j = 0, k = left;

        //Combinar los arreglos temporales en orden ascendente
        while (i < leftSize && j < rightSize)
        {
            if (leftArray[i].CompareTo(rightArray[j]) <= 0)
            {
                array[k] = leftArray[i];
                i++; 
            }
            else
            {
                array[k] = rightArray[j];
                j++;
            }
            k++;
        }

        // Copiar los elementos restantes de leftArray en caso de haber
        while (i < leftSize)
        {
            array[k] = leftArray[i];
            i++;
            k++;
        }

        // Copiar los elementos restantes de rightArray en caso de haber
        while (j < rightSize)
        {
            array[k] = rightArray[j];
            j++;
            k++;
        }

    }
}