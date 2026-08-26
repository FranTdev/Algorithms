namespace SortingAlgorithms.Benchmarks;

using BenchmarkDotNet.Attributes;
using SortingAlgorithms.Core;

/// <summary>
/// Compares execution time and memory allocation across all sorting algorithms.
/// </summary>
[MemoryDiagnoser] // Mide la memoria RAM utilizada y llamadas al Garbage Collector
public class SortingBenchmarks
{
	private int[] _originalArray = [];
	private BubbleSort<int> _bubbleSort = null!;
	private QuickSort<int> _quickSort = null!;
	private MergeSort<int> _mergeSort = null!;
	private HeapSort<int> _heapSort = null!;

	// Probaremos con un array de 1,000 elementos
	[Params(1000)]
	public int N;

	[GlobalSetup]
	public void Setup()
	{
		_bubbleSort = new BubbleSort<int>();
		_quickSort = new QuickSort<int>();
		_mergeSort = new MergeSort<int>();
		_heapSort = new HeapSort<int>();

		// Generar un array aleatorio consistente
		Random random = new(42);
		_originalArray = new int[N];
		for (int i = 0; i < N; i++)
		{
			_originalArray[i] = random.Next(-1000, 1000);
		}
	}

	// Método auxiliar para no alterar el array original en cada iteración
	private int[] GetCopy() => (int[])_originalArray.Clone();

	[Benchmark]
	public void BubbleSort() => _bubbleSort.Sort(GetCopy());

	[Benchmark]
	public void QuickSort() => _quickSort.Sort(GetCopy());

	[Benchmark]
	public void MergeSort() => _mergeSort.Sort(GetCopy());

	[Benchmark]
	public void HeapSort() => _heapSort.Sort(GetCopy());
}