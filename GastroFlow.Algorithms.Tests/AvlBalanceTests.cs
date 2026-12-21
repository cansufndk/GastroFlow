using GastroFlow.Algorithms.Generators;
using GastroFlow.Algorithms.Models;
using GastroFlow.Algorithms.Trees;
using Xunit;

namespace GastroFlow.Algorithms.Tests;

public class AvlBalanceTests
{
    // Artan sırada eklenen 1000 kaydı test eder.
    [Fact]
    public void Insert_SortedInput_RemainsBalanced()
    {
        var tree = new AvlTree();

        for (int i = 1; i <= 1000; i++)
        {
            tree.Insert(new MenuRecord(i, $"Item {i}", 5m));
        }

        Assert.Equal(1000, tree.Count);
        Assert.True(tree.IsBalanced());
        Assert.True(tree.Height <= 15);
    }

    // Azalan sırada eklenen kayıtları test eder.
    [Fact]
    public void Insert_ReverseInput_RemainsBalanced()
    {
        var tree = new AvlTree();

        for (int i = 1000; i >= 1; i--)
        {
            tree.Insert(new MenuRecord(i, $"Item {i}", 5m));
        }

        Assert.Equal(1000, tree.Count);
        Assert.True(tree.IsBalanced());
        Assert.True(tree.Height <= 15);
    }

    // Rastgele sırada eklenen kayıtları test eder.
    [Fact]
    public void Insert_RandomInput_RemainsBalanced()
    {
        var tree = new AvlTree();

        var records = DataGenerator.Generate(1000);

        foreach (var record in records)
            tree.Insert(record);

        Assert.Equal(1000, tree.Count);
        Assert.True(tree.IsBalanced());

        Assert.Equal(Enumerable.Range(1, 1000), tree.GetAllOrdered().Select(item => item.Id));
    }

    // Silme sonrasında AVL dengesinin korunmasını test eder.
    [Fact]
    public void Delete_MultipleRecords_RemainsBalanced()
    {
        var tree = new AvlTree();

        foreach (var record in DataGenerator.Generate(100))
            tree.Insert(record);

        for (int i = 1; i <= 50; i++)
        {
            Assert.True(tree.Delete(i));

            // Her silme işleminden sonra denge kontrol edilir.
            Assert.True(tree.IsBalanced());
        }

        Assert.Equal(50, tree.Count);

        Assert.Equal(Enumerable.Range(51, 50), tree.GetAllOrdered().Select(item => item.Id));
    }

    // Bütün kayıtlar silindiğinde ağacın boşalmasını test eder.
    [Fact]
    public void Delete_AllRecords_ProducesEmptyTree()
    {
        var tree = new AvlTree();

        foreach (var record in DataGenerator.Generate(100))
            tree.Insert(record);

        for (int i = 1; i <= 100; i++)
        {
            Assert.True(tree.Delete(i));
            Assert.True(tree.IsBalanced());
        }

        Assert.Equal(0, tree.Count);
        Assert.Equal(0, tree.Height);
        Assert.Null(tree.RootId);
        Assert.Empty(tree.GetAllOrdered());
    }
}
