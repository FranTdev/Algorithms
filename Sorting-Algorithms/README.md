# Sorting-Algorithms

The .NET 10 solution with the four sorting algorithms, the tests and the benchmark.

- `src/SortingAlgorithms.Core`: `BubbleSort`, `QuickSort`, `MergeSort`, `HeapSort`.
- `tests/SortingAlgorithms.Tests`: xUnit tests.
- `benchmarks/SortingAlgorithms.Benchmarks`: BenchmarkDotNet comparison.

```bash
dotnet test
dotnet run -c Release --project benchmarks/SortingAlgorithms.Benchmarks
```

Memory use, without the copy of the input array:

- BubbleSort sorts in place and uses O(1) extra memory.
- HeapSort sorts in place. Its `Heapify` is recursive, so it uses O(log n) stack space.
- QuickSort sorts in place, but the recursion uses stack space: O(log n) on average and O(n)
  in the worst case, for example on an array that is already sorted.
- MergeSort creates temporary arrays when it merges, so it uses O(n) extra memory.

Benchmark results and more details are in the [main README](../README.md).
