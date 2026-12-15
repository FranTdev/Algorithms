namespace SortingAlgorithms.Tests;

using SortingAlgorithms.Core;
using Xunit;

/// <summary>
/// Contains unit test for the QuickSort implementation.
/// </summary>

public class QuickSortTests
{
    [Fact]
    public void Sort_UnorderedArrayOfIntegeres_SortsInAscendingOrder()
    {
        var sorter = new QuickSort<int>();
        int[] input = [5, 2, 8, 1, 9, 3];
        int[] expected = [1, 2, 3, 5, 8, 9];

        sorter.Sort(input);

        Assert.Equal(expected, input);
    }

    [Fact]
    public void Sort_AlreadySortedArray_RemainsUnchanged()
    {
        var sorter = new QuickSort<int>();
        int[] input = [1, 2, 3, 4, 5];
        int[] expected = [1, 2, 3, 4, 5];

        sorter.Sort(input);

        Assert.Equal(expected, input);
    }

    [Fact]
    public void Sort_ArrayWithDuplicatesAndNegatives_SortsCorrectly()
    {
        var sorter = new QuickSort<int>();
        int[] input = [-3, 10, -3, 0, 5, -1];
        int[] expected = [-3, -3, -1, 0, 5, 10];

        sorter.Sort(input);

        Assert.Equal(expected, input);
    }

    [Fact]
    public void Sort_EmptyArray_DoesNotThrow()
    {
        var sorter = new QuickSort<int>();
        int[] input = [];

        sorter.Sort(input);
        Assert.Empty(input);
    }

    [Fact]
    public void Sort_ArrayOfStrings_SortsAlphabetically()
    {
        var sorter = new QuickSort<string>();
        string[] input = ["banana", "apple", "cherry", "date"];
        string[] expected = ["apple", "banana", "cherry", "date"];

        sorter.Sort(input);

        Assert.Equal(expected, input);
    }

    [Fact]
    public void Sort_LargeSortedArray_DoesNotOverflowTheStack()
    {
        // With the last element as pivot, a sorted array is the worst case for the recursion depth.
        var sorter = new QuickSort<int>();
        int[] input = Enumerable.Range(0, 200_000).ToArray();
        int[] expected = (int[])input.Clone();

        sorter.Sort(input);

        Assert.Equal(expected, input);
    }
}
