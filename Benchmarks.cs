// -----------------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
// -----------------------------------------------------------------------

using BenchmarkDotNet.Attributes;
using Microsoft.VSDiagnostics;
using System;
using System.Buffers;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;


namespace BenchmarkMemory;

// For more information on the VS BenchmarkDotNet Diagnosers see https://learn.microsoft.com/visualstudio/profiling/profiling-with-benchmark-dotnet
//[CPUUsageDiagnoser]
[RankColumn]
[MemoryDiagnoser]
public class Benchmarks
{
    const int CountThreads = 1_000;
    const int Count = 2_000;
    const int ArrayLenght = 50;

    [Benchmark(Baseline = true)]
    public void ArrayTest()
    {
        Task.WaitAll(
           Enumerable.Range(0, CountThreads)
                .Select(_ => Task.Run(() =>
                {
                    // Какой-то сложный объект
                    var result = new int[Count][];

                    // Подготовка данных
                    for (var i = 0; i < Count; i++)
                    {
                        result[i] = new int[ArrayLenght];

                        Test(result[i]);
                    }

                    // Используем данные
                    var count = 0;
                    foreach (var item in result)
                        count += item.Length;
                })
            )
         );
    }


    [Benchmark]
    public void ArrayPoolTest()
    {
        Task.WaitAll(
           Enumerable.Range(0, CountThreads)
                .Select(_ => Task.Run(() =>
                {
                    var result = new Memory<int>[Count];

                    try
                    {
                        // Подготовка данных
                        for (var i = 0; i < Count; i++)
                        {
                            result[i] = ArrayPool<int>.Shared.Rent(ArrayLenght)
                                .AsMemory()[..50];

                            Test(result[i].Span);
                        }

                        // Используем данные
                        var count = 0;
                        foreach (var item in result)
                            count += item.Length;
                    }
                    finally
                    {
                        // Возвращаем массивы в пул
                        foreach (var array in result)
                            if (MemoryMarshal.TryGetArray(array, out ArraySegment<int> segment))
                                ArrayPool<int>.Shared.Return(segment.Array);
                    }
                })
            )
         );
    }

    [Benchmark]
    public void ArenaAllocatorTest()
    {
        Task.WaitAll(
           Enumerable.Range(0, CountThreads)
                .Select(_ => Task.Run(() =>
                {
                    // Алокатор, при выходе возращает в пулл выделенные ресурсы
                    using var allocator = ArenaAllocator<int>.Get();

                    var result = new Memory<int>[Count];

                    // Подготовка данных
                    for (var i = 0; i < Count; i++)
                    {
                        result[i] = allocator.Alloc(ArrayLenght);
                        Test(result[i].Span);
                    }

                    // Используем данные
                    var count = 0;
                    foreach (var item in result)
                        count += item.Length;
                })
            )
         );
    }

    private static void Test(Span<int> array)
    {
        for (var j = 0; j < array.Length; j++)
            array[j] = 34;
    }
}
