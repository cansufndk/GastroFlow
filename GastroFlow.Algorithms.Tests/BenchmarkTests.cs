using GastroFlow.Algorithms.Benchmarks;
using GastroFlow.Algorithms.Generators;
using Xunit;

namespace GastroFlow.Algorithms.Tests;

public class BenchmarkTests
{
    // Aynı seed kullanıldığında aynı verilerin üretilmesini test eder.
    [Fact]
    public void DataGenerator_SameSeed_ProducesSameData()
    {
        var first = DataGenerator.Generate(100, 42);
        var second = DataGenerator.Generate(100, 42);

        Assert.Equal(
            first.Select(item => (item.Id, item.Name, item.Price)),
            second.Select(item => (item.Id, item.Name, item.Price))
        );
    }

    // Üretilen kayıtların benzersiz ID değerlerini test eder.
    [Fact]
    public void DataGenerator_ProducesUniqueIds()
    {
        var records = DataGenerator.Generate(1000);

        Assert.Equal(1000, records.Count);

        Assert.Equal(1000, records.Select(item => item.Id).Distinct().Count());
    }

    // Benchmark sonuçlarının doğru sayıda oluşmasını test eder.
    [Fact]
    public void Benchmark_ReturnsExpectedResults()
    {
        var service = new BenchmarkService();

        var results = service.Run(new[] { 100, 200, 300 }, searchCount: 50, repetitions: 2);

        // 3 veri yapısı x 3 veri büyüklüğü.
        Assert.Equal(9, results.Count);

        Assert.All(results, result =>
        {
            Assert.True(result.InsertMilliseconds >= 0);
            Assert.True(result.SearchMilliseconds >= 0);
            Assert.Equal(50, result.SearchOperations);
            Assert.Equal(2, result.Repetitions);
        });
    }

    // Bütün veri yapılarının aynı arama sonucunu
    // üretmesini kontrol eder.
    [Fact]
    public void Benchmark_AllStructures_ReturnSameSearchResults()
    {
        var service = new BenchmarkService();

        var results = service.Run(new[] { 100, 200, 300 }, searchCount: 100, repetitions: 2);

        foreach (var group in results.GroupBy(result => result.DatasetSize))
        {
            Assert.Single(group.Select(result => result.FoundRecords).Distinct());
        }
    }
}
