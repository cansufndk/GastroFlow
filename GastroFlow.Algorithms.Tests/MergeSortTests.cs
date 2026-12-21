using GastroFlow.Algorithms.Models;
using GastroFlow.Algorithms.Sorting;
using Xunit;

namespace GastroFlow.Algorithms.Tests;

public class MergeSortTests
{
    // Test verilerini oluşturur.
    private static MenuRecord[] CreateRecords(int[] ids)
    {
        return ids.Select(id => new MenuRecord(id, $"Item {id}", id)).ToArray();
    }

    // Karışık kayıtların sıralanmasını test eder.
    [Fact]
    public void SortById_SortsUnorderedRecords()
    {
        var records = CreateRecords(new[] { 40, 10, 30, 20 });

        var result = MergeSort.SortById(records);

        Assert.Equal(new[] { 10, 20, 30, 40 }, result.Select(item => item.Id));
    }

    // Zaten sıralı olan kayıtları test eder.
    [Fact]
    public void SortById_HandlesSortedInput()
    {
        var records = CreateRecords(new[] { 10, 20, 30, 40 });

        var result = MergeSort.SortById(records);

        Assert.Equal(new[] { 10, 20, 30, 40 }, result.Select(item => item.Id));
    }

    // Ters sıralanmış kayıtları test eder.
    [Fact]
    public void SortById_HandlesReverseInput()
    {
        var records = CreateRecords(new[] { 40, 30, 20, 10 });

        var result = MergeSort.SortById(records);

        Assert.Equal(new[] { 10, 20, 30, 40 }, result.Select(item => item.Id));
    }

    // Boş dizinin hata oluşturmamasını test eder.
    [Fact]
    public void SortById_HandlesEmptyInput()
    {
        var result = MergeSort.SortById(Array.Empty<MenuRecord>());

        Assert.Empty(result);
    }

    // Tek elemanlı diziyi test eder.
    [Fact]
    public void SortById_HandlesSingleRecord()
    {
        var records = CreateRecords(new[] { 10 });

        var result = MergeSort.SortById(records);

        Assert.Single(result);
        Assert.Equal(10, result[0].Id);
    }

    // Fiyat üzerinden sıralama işlemini test eder.
    [Fact]
    public void SortByPrice_SortsCorrectly()
    {
        var records = new[]
        {
            new MenuRecord(1, "Pizza", 8m),
            new MenuRecord(2, "Coffee", 2m),
            new MenuRecord(3, "Burger", 5m),
        };

        var result = MergeSort.SortByPrice(records);

        Assert.Equal(new[] { 2m, 5m, 8m }, result.Select(item => item.Price));
    }

    // Orijinal dizinin değişmediğini kontrol eder.
    [Fact]
    public void Sort_DoesNotModifyOriginalInput()
    {
        var records = CreateRecords(new[] { 30, 10, 20 });

        MergeSort.SortById(records);

        Assert.Equal(new[] { 30, 10, 20 }, records.Select(item => item.Id));
    }

    // Eşit fiyatlı kayıtların sırasının korunduğunu test eder.
    [Fact]
    public void SortByPrice_PreservesEqualValueOrder()
    {
        var records = new[]
        {
            new MenuRecord(1, "Burger", 5m),
            new MenuRecord(2, "Coffee", 2m),
            new MenuRecord(3, "Cake", 5m),
        };

        var result = MergeSort.SortByPrice(records);

        Assert.Equal(new[] { 2, 1, 3 }, result.Select(item => item.Id));
    }
}
