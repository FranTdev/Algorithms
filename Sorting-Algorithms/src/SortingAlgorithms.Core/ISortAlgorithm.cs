namespace SortingAlgorithms.Core;

/// <summary>
/// Defines a contract for sorting algorithms
/// </summary>
/// <typeparam name="T">The type of elements to sort. Must implement IComparable.</typeparam>
public interface ISortAlgorithm<T> where T : IComparable<T>
{
    /// <summary>
    /// Gets the display name of the sorting algorithm.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Sorts an array in-place in ascending order.
    /// </summary>
    /// <param name="array"> The array of elements to be sorted.</param>
    void Sort(T[] array);
}