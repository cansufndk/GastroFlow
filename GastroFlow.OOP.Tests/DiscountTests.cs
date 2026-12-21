using GastroFlow.Application.Patterns;
using GastroFlow.Application.Services;
using GastroFlow.Domain.Interfaces;
using GastroFlow.Domain.Models;
using Xunit;

namespace GastroFlow.OOP.Tests;

public class DiscountTests
{
    // Toplam 30 Euro değerinde örnek sipariş oluşturur.
    private static Order CreateOrder()
    {
        var order = new Order(1, 3);

        order.AddItem(new Food(1, "Pizza", 10m, 1, false), 2);

        order.AddItem(new Drink(2, "Cola", 5m, 2, 330), 2);

        return order;
    }

    // İndirim uygulanmadığında toplam değişmemelidir.
    [Fact]
    public void NoDiscount_PreservesTotal()
    {
        var order = CreateOrder();
        var service = new OrderPricingService();

        service.ApplyDiscount(order, new NoDiscount());

        Assert.Equal(0m, order.DiscountAmount);
        Assert.Equal(30m, order.Total);
    }

    // Yüzdelik indirim hesaplamasını test eder.
    [Fact]
    public void PercentageDiscount_CalculatesCorrectTotal()
    {
        var order = CreateOrder();
        var service = new OrderPricingService();

        service.ApplyDiscount(order, new PercentageDiscount(10m));

        Assert.Equal(3m, order.DiscountAmount);
        Assert.Equal(27m, order.Total);
    }

    // Sadece seçilen kategoriye indirim uygulanır.
    [Fact]
    public void CategoryDiscount_AffectsOnlySelectedCategory()
    {
        var order = CreateOrder();
        var service = new OrderPricingService();

        service.ApplyDiscount(order, new CategoryDiscount(1, 20m));

        Assert.Equal(4m, order.DiscountAmount);
        Assert.Equal(26m, order.Total);
    }

    // Geçersiz indirim oranları kabul edilmez.
    [Theory]
    [InlineData(-10)]
    [InlineData(101)]
    public void PercentageDiscount_RejectsInvalidRate(int rate)
    {
        Assert.Throws<ArgumentException>(() => new PercentageDiscount(rate));
    }

    // Strategy Pattern ve Polymorphism test edilir.
    [Fact]
    public void Strategies_ProduceDifferentTotals()
    {
        var order = CreateOrder();
        var service = new OrderPricingService();

        IDiscountStrategy[] strategies =
        {
            new NoDiscount(),
            new PercentageDiscount(10m),
            new CategoryDiscount(1, 20m),
        };

        var totals = strategies
            .Select(strategy => service.CalculateTotal(order, strategy))
            .ToArray();

        Assert.Equal(new[] { 30m, 27m, 26m }, totals);
    }

    // Sipariş içeriği değişince eski indirim sıfırlanır.
    [Fact]
    public void AddItem_ResetsExistingDiscount()
    {
        var order = CreateOrder();
        var service = new OrderPricingService();

        service.ApplyDiscount(order, new PercentageDiscount(10m));

        order.AddItem(new Food(3, "Pasta", 5m, 1, false), 1);

        Assert.Equal(0m, order.DiscountAmount);
        Assert.Equal(35m, order.Total);
    }
}
