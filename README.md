# Algorithms

Four sorting algorithms in C# (.NET 10), with xUnit tests and BenchmarkDotNet.

I wrote them to practise the classic algorithms and to see the real difference in time and
memory, not only the Big O on paper.

## What is inside

The code is in `Sorting-Algorithms/`.

- `src/SortingAlgorithms.Core`: `BubbleSort`, `QuickSort` (Lomuto partition, middle pivot), `MergeSort` and
  `HeapSort` (binary max-heap). All of them implement `ISortAlgorithm<T>` and sort an array in
  place, for any `T` that implements `IComparable<T>`.
- `tests/SortingAlgorithms.Tests`: 17 xUnit tests. They cover unsorted and already sorted arrays (also 200,000 items),
  duplicates and negative numbers, empty arrays and strings.
- `benchmarks/SortingAlgorithms.Benchmarks`: compares the four algorithms on the same 1,000
  random integers, with `MemoryDiagnoser` on.

## How to run it

You need the .NET 10 SDK.

```bash
cd Sorting-Algorithms
dotnet test
dotnet run -c Release --project benchmarks/SortingAlgorithms.Benchmarks
```

The benchmark takes about 3 minutes.

## Results

One run on my PC (AMD Ryzen 5 3600, Windows 11, .NET 10.0.13), N = 1,000:

| Algorithm | Mean | Allocated |
|---|---:|---:|
| QuickSort | 18.73 μs | 3.93 KB |
| MergeSort | 41.67 μs | 94.07 KB |
| HeapSort | 45.24 μs | 3.93 KB |
| BubbleSort | 1,789.08 μs | 3.93 KB |

The 3.93 KB in every row is the copy of the input array that each run sorts. MergeSort is the
only one that allocates more, because it creates temporary arrays when it merges.
Your numbers will be different on another machine. Even on my PC they move: in an earlier run
HeapSort took 31 μs and MergeSort 58 μs, so treat small gaps as noise.

## What is missing

- Only sorting so far. There are no data structures yet.
- The benchmark uses one size (1,000) and random data only.
