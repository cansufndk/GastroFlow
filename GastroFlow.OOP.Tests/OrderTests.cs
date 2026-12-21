using GastroFlow.Domain.Enums;
using GastroFlow.Domain.Models;
using Xunit;

namespace GastroFlow.OOP.Tests;

public class OrderTests
{
    // Testlerde kullanılacak örnek ürünü oluşturur.
    private static Food CreateFood()
    {
        return new Food(1, "Burger", 5m, 1, false);
    }

    // Yeni sipariş Pending durumunda başlamalıdır.
    [Fact]
    public void Order_StartsWithPendingStatus()
    {
        var order = new Order(1, 3);

        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
    }

    // Ürün ve miktar üzerinden toplam hesaplanır.
    [Fact]
    public void AddItem_CalculatesCorrectTotal()
    {
        var order = new Order(1, 3);

        order.AddItem(CreateFood(), 3);

        Assert.Equal(15m, order.Subtotal);
        Assert.Equal(15m, order.Total);
    }

    // Geçersiz miktar siparişe eklenemez.
    [Fact]
    public void AddItem_RejectsInvalidQuantity()
    {
        var order = new Order(1, 3);

        Assert.Throws<ArgumentException>(() => order.AddItem(CreateFood(), 0));

        Assert.Empty(order.Items);
    }

    // Satışa kapalı ürün siparişe eklenemez.
    [Fact]
    public void AddItem_RejectsUnavailableProduct()
    {
        var order = new Order(1, 3);
        var food = CreateFood();

        food.SetAvailability(false);

        Assert.Throws<InvalidOperationException>(() => order.AddItem(food, 1));

        Assert.Empty(order.Items);
    }

    // Ürün fiyatı değişse bile eski sipariş fiyatı korunur.
    [Fact]
    public void OrderItem_PreservesOriginalPrice()
    {
        var order = new Order(1, 3);
        var food = CreateFood();

        order.AddItem(food, 2);

        food.UpdatePrice(10m);

        Assert.Equal(10m, order.Subtotal);
    }

    // Boş sipariş hazırlanmaya başlanamaz.
    [Fact]
    public void StartPreparing_RejectsEmptyOrder()
    {
        var order = new Order(1, 3);

        Assert.Throws<InvalidOperationException>(() => order.StartPreparing());

        Assert.Equal(OrderStatus.Pending, order.Status);
    }

    // Siparişin normal yaşam döngüsünü test eder.
    [Fact]
    public void Order_CompletesSuccessfully()
    {
        var order = new Order(1, 3);

        order.AddItem(CreateFood(), 2);
        order.StartPreparing();
        order.Complete();

        Assert.Equal(OrderStatus.Completed, order.Status);
    }

    // Tamamlanan sipariş değiştirilemez.
    [Fact]
    public void CompletedOrder_RejectsModification()
    {
        var order = new Order(1, 3);

        order.AddItem(CreateFood(), 1);
        order.StartPreparing();
        order.Complete();

        Assert.Throws<InvalidOperationException>(() => order.AddItem(CreateFood(), 2));

        Assert.Equal(5m, order.Total);
    }

    // Sipariş iptal işlemini test eder.
    [Fact]
    public void Cancel_ChangesOrderStatus()
    {
        var order = new Order(1, 3);

        order.Cancel();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    // Hazırlanan siparişin son ürünü silinemez.
    [Fact]
    public void PreparingOrder_CannotBecomeEmpty()
    {
        var order = new Order(1, 3);

        order.AddItem(CreateFood(), 1);
        order.StartPreparing();

        Assert.Throws<InvalidOperationException>(() => order.RemoveItem(1));

        Assert.Single(order.Items);
    }

    // Ürün silindiğinde toplam yeniden hesaplanır.
    [Fact]
    public void RemoveItem_UpdatesTotal()
    {
        var order = new Order(1, 3);

        order.AddItem(CreateFood(), 2);
        order.RemoveItem(1);

        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
    }
}
