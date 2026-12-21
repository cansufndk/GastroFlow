using GastroFlow.Algorithms.Interfaces;
using GastroFlow.Algorithms.Linear;
using GastroFlow.Algorithms.Models;
using GastroFlow.Algorithms.Trees;
using Xunit;

namespace GastroFlow.Algorithms.Tests;

public class RecordStoreTests
{
    // Test edilecek veri yapısını oluşturur.
    private static IRecordStore CreateStore(string type)
    {
        return type switch
        {
            "List" => new ListStore(),
            "BST" => new BinarySearchTree(),
            "AVL" => new AvlTree(),

            _ => throw new ArgumentException("Unknown structure."),
        };
    }

    // Boş veri yapısının doğru çalışmasını test eder.
    [Theory]
    [InlineData("List")]
    [InlineData("BST")]
    [InlineData("AVL")]
    public void EmptyStore_ReturnsExpectedResults(string type)
    {
        var store = CreateStore(type);

        Assert.Equal(0, store.Count);
        Assert.Null(store.Search(1));
        Assert.False(store.Delete(1));
        Assert.Empty(store.GetAllOrdered());
    }

    // Yeni kaydın başarıyla eklenmesini test eder.
    [Theory]
    [InlineData("List")]
    [InlineData("BST")]
    [InlineData("AVL")]
    public void Insert_AddsRecordSuccessfully(string type)
    {
        var store = CreateStore(type);

        var record = new MenuRecord(1, "Burger", 5m);

        Assert.True(store.Insert(record));
        Assert.Equal(1, store.Count);
        Assert.Equal("Burger", store.Search(1)?.Name);
    }

    // Aynı ID'nin tekrar eklenmesini engeller.
    [Theory]
    [InlineData("List")]
    [InlineData("BST")]
    [InlineData("AVL")]
    public void Insert_RejectsDuplicateId(string type)
    {
        var store = CreateStore(type);

        store.Insert(new MenuRecord(1, "Burger", 5m));

        bool result = store.Insert(new MenuRecord(1, "Pizza", 8m));

        Assert.False(result);
        Assert.Equal(1, store.Count);
        Assert.Equal("Burger", store.Search(1)?.Name);
    }

    // Mevcut olmayan kaydın aranmasını test eder.
    [Theory]
    [InlineData("List")]
    [InlineData("BST")]
    [InlineData("AVL")]
    public void Search_ReturnsNullForMissingId(string type)
    {
        var store = CreateStore(type);

        store.Insert(new MenuRecord(1, "Burger", 5m));

        Assert.Null(store.Search(99));
    }

    // Mevcut kaydın güncellenmesini test eder.
    [Theory]
    [InlineData("List")]
    [InlineData("BST")]
    [InlineData("AVL")]
    public void Update_ChangesExistingRecord(string type)
    {
        var store = CreateStore(type);

        store.Insert(new MenuRecord(1, "Burger", 5m));

        bool result = store.Update(new MenuRecord(1, "Cheeseburger", 7m));

        Assert.True(result);
        Assert.Equal(1, store.Count);

        var updated = store.Search(1);

        Assert.NotNull(updated);
        Assert.Equal("Cheeseburger", updated.Name);
        Assert.Equal(7m, updated.Price);
    }

    // Bulunmayan kaydın güncellenmesini engeller.
    [Theory]
    [InlineData("List")]
    [InlineData("BST")]
    [InlineData("AVL")]
    public void Update_ReturnsFalseForMissingId(string type)
    {
        var store = CreateStore(type);

        bool result = store.Update(new MenuRecord(99, "Pizza", 8m));

        Assert.False(result);
        Assert.Equal(0, store.Count);
    }

    // Mevcut kaydın silinmesini test eder.
    [Theory]
    [InlineData("List")]
    [InlineData("BST")]
    [InlineData("AVL")]
    public void Delete_RemovesExistingRecord(string type)
    {
        var store = CreateStore(type);

        store.Insert(new MenuRecord(1, "Burger", 5m));
        store.Insert(new MenuRecord(2, "Pizza", 8m));

        Assert.True(store.Delete(1));
        Assert.Null(store.Search(1));
        Assert.NotNull(store.Search(2));
        Assert.Equal(1, store.Count);
    }

    // Bulunmayan kayıt silindiğinde veri değişmemelidir.
    [Theory]
    [InlineData("List")]
    [InlineData("BST")]
    [InlineData("AVL")]
    public void Delete_ReturnsFalseForMissingId(string type)
    {
        var store = CreateStore(type);

        store.Insert(new MenuRecord(1, "Burger", 5m));

        Assert.False(store.Delete(99));
        Assert.Equal(1, store.Count);
    }

    // Kayıtların ID değerine göre sıralanmasını test eder.
    [Theory]
    [InlineData("List")]
    [InlineData("BST")]
    [InlineData("AVL")]
    public void GetAllOrdered_ReturnsSortedRecords(string type)
    {
        var store = CreateStore(type);

        foreach (int id in new[] { 40, 10, 30, 20 })
        {
            store.Insert(new MenuRecord(id, $"Item {id}", 5m));
        }

        Assert.Equal(new[] { 10, 20, 30, 40 }, store.GetAllOrdered().Select(item => item.Id));
    }

    // İki çocuklu düğüm silindiğinde diğer kayıtlar korunur.
    [Theory]
    [InlineData("BST")]
    [InlineData("AVL")]
    public void Delete_TwoChildren_PreservesTree(string type)
    {
        var store = CreateStore(type);

        foreach (int id in new[] { 40, 20, 60, 10, 30, 50, 70 })
        {
            store.Insert(new MenuRecord(id, $"Item {id}", 5m));
        }

        Assert.True(store.Delete(40));
        Assert.Null(store.Search(40));
        Assert.Equal(6, store.Count);

        Assert.Equal(
            new[] { 10, 20, 30, 50, 60, 70 },
            store.GetAllOrdered().Select(item => item.Id)
        );
    }
}
