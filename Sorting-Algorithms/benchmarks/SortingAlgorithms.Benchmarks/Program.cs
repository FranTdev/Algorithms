using BenchmarkDotNet.Running;
using SortingAlgorithms.Benchmarks;

// Ejecuta la suite de pruebas de rendimiento
BenchmarkRunner.Run<SortingBenchmarks>();