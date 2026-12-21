using GastroFlow.Algorithms.Models;
using GastroFlow.Algorithms.Trees;
using Xunit;

namespace GastroFlow.Algorithms.Tests;

public class AvlRotationTests
{
    // Dört farklı rotasyon senaryosunu test eder.
    [Theory]
    [InlineData(30, 20, 10, "LL", 1)]
    [InlineData(10, 20, 30, "RR", 1)]
    [InlineData(30, 10, 20, "LR", 2)]
    [InlineData(10, 30, 20, "RL", 2)]
    public void Insert_PerformsCorrectRotation(
        int first,
        int second,
        int third,
        string expectedRotation,
        int expectedCount
    )
    {
        // Arrange: Test ortamını hazırlar.
        var tree = new AvlTree();

        // Act: Kayıtları ağaca ekler.
        tree.Insert(new MenuRecord(first, "Item 1", 5m));
        tree.Insert(new MenuRecord(second, "Item 2", 5m));
        tree.Insert(new MenuRecord(third, "Item 3", 5m));

        // Assert: Beklenen sonuçları doğrular.
        Assert.Equal(20, tree.RootId);
        Assert.Equal(2, tree.Height);
        Assert.Equal(3, tree.Count);

        Assert.Equal(expectedRotation, tree.LastRotation);

        Assert.Equal(expectedCount, tree.RotationCount);

        Assert.True(tree.IsBalanced());

        Assert.Equal(new[] { 10, 20, 30 }, tree.GetAllOrdered().Select(item => item.Id));
    }
}
