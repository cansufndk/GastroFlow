using System.Diagnostics;
using GastroFlow.Algorithms.Generators;
using GastroFlow.Algorithms.Interfaces;
using GastroFlow.Algorithms.Linear;
using GastroFlow.Algorithms.Models;
using GastroFlow.Algorithms.Trees;

namespace GastroFlow.Algorithms.Benchmarks;

// Farklı veri yapılarının performansını karşılaştırır.
public class BenchmarkService
{
    public IReadOnlyList<BenchmarkResult> Run(
        int[]? datasetSizes = null,
        int searchCount = 1000,
        int repetitions = 5
    )
    {
        // Üç farklı büyüklükte veri kümesi kullanılır.
        datasetSizes ??= new[] { 1000, 5000, 10000 };

        if (searchCount <= 0 || repetitions <= 0)
            throw new ArgumentException("Invalid benchmark configuration.");

        var results = new List<BenchmarkResult>();

        // Karşılaştırılacak veri yapıları.
        var structures = new (string Name, Func<IRecordStore> Create)[]
        {
            ("List", () => new ListStore()),
            ("BST", () => new BinarySearchTree()),
            ("AVL", () => new AvlTree()),
        };

        // Warm-up:
        // İlk çalıştırmadaki JIT maliyetini azaltır.
        var warmupData = DataGenerator.Generate(100);

        foreach (var structure in structures)
        {
            var store = structure.Create();

            foreach (var record in warmupData)
                store.Insert(record);

            store.Search(50);
        }

        foreach (int size in datasetSizes)
        {
            // Bütün veri yapıları aynı kayıtları kullanır.
            var records = DataGenerator.Generate(size);

            // Bütün veri yapıları aynı ID'leri arar.
            var searchIds = DataGenerator.GenerateSearchIds(size, searchCount);

            var insertTimes = new double[structures.Length];
            var searchTimes = new double[structures.Length];
            var foundCounts = new int[structures.Length];

            // Ölçümleri birden fazla kez tekrarlar.
            for (int run = 0; run < repetitions; run++)
            {
                for (int offset = 0; offset < structures.Length; offset++)
                {
                    // Ölçüm sırasını değiştirerek sıra etkisini azaltır.
                    int index = (run + offset) % structures.Length;

                    // Her ölçümde yeni ve boş veri yapısı oluşturulur.
                    var store = structures[index].Create();

                    // INSERTION BENCHMARK
                    var stopwatch = Stopwatch.StartNew();

                    foreach (var record in records)
                        store.Insert(record);

                    stopwatch.Stop();

                    insertTimes[index] += stopwatch.Elapsed.TotalMilliseconds;

                    if (store.Count != size)
                        throw new InvalidOperationException("Insertion count mismatch.");

                    // SEARCH BENCHMARK
                    int found = 0;

                    stopwatch.Restart();

                    foreach (int id in searchIds)
                    {
                        if (store.Search(id) is not null)
                            found++;
                    }

                    stopwatch.Stop();

                    searchTimes[index] += stopwatch.Elapsed.TotalMilliseconds;

                    foundCounts[index] = found;

                    // Arama sonuçlarının doğruluğunu kontrol eder.
                    int expectedFound = searchIds.Count(id => id >= 1 && id <= size);

                    if (found != expectedFound)
                        throw new InvalidOperationException("Search result mismatch.");
                }
            }

            // Tekrarlanan ölçümlerin ortalamasını hesaplar.
            for (int i = 0; i < structures.Length; i++)
            {
                results.Add(
                    new BenchmarkResult
                    {
                        Structure = structures[i].Name,
                        DatasetSize = size,
                        SearchOperations = searchCount,
                        Repetitions = repetitions,

                        InsertMilliseconds = insertTimes[i] / repetitions,

                        SearchMilliseconds = searchTimes[i] / repetitions,

                        FoundRecords = foundCounts[i],
                    }
                );
            }
        }

        return results.AsReadOnly();
    }
}
