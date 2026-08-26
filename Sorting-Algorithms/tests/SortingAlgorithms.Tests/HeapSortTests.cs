namespace SortingAlgorithms.Test;

using SortingAlgorithms.Core;
using Xunit;

/// <summary>
/// Contains unit test for the HeapSort implementation.
/// </summary>
public class HeapSortTest
{
    [Fact]
    public void Sort_UnorderedArrayOfIntegers_SortsInAscendingOrder()
    {
        var sorter = new HeapSort<int>();
        int[] input = [5, 2, 8, 1, 9, 3];
        int[] expected = [1, 2, 3, 5, 8, 9];

        sorter.Sort(input);
        Assert.Equal(expected, input);
    }
}