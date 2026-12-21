using GastroFlow.Domain.Models;
using Xunit;

namespace GastroFlow.OOP.Tests;

public class MenuItemTests
{
    // Geçerli bir ürünün oluşturulmasını test eder.
    [Fact]
    public void Food_CreatesValidMenuItem()
    {
        var food = new Food(1, "Burger", 5m, 1, false);

        Assert.Equal(1, food.Id);
        Assert.Equal("Burger", food.Name);
        Assert.Equal(5m, food.Price);
        Assert.True(food.IsAvailable);
    }

    // Geçersiz fiyatların kabul edilmediğini test eder.
    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Food_RejectsInvalidPrice(int price)
    {
        Assert.Throws<ArgumentException>(() => new Food(1, "Burger", price, 1, false));
    }

    // Boş ürün adının kabul edilmediğini test eder.
    [Fact]
    public void Food_RejectsEmptyName()
    {
        Assert.Throws<ArgumentException>(() => new Food(1, "", 5m, 1, false));
    }

    // Encapsulation: Fiyat kontrollü şekilde güncellenir.
    [Fact]
    public void UpdatePrice_ChangesProductPrice()
    {
        var food = new Food(1, "Burger", 5m, 1, false);

        food.UpdatePrice(7m);

        Assert.Equal(7m, food.Price);
    }

    // Hatalı güncellemede mevcut fiyat korunmalıdır.
    [Fact]
    public void UpdatePrice_InvalidPrice_PreservesOldPrice()
    {
        var food = new Food(1, "Burger", 5m, 1, false);

        Assert.Throws<ArgumentException>(() => food.UpdatePrice(-10m));

        Assert.Equal(5m, food.Price);
    }

    // Ürünün satışa kapatılmasını test eder.
    [Fact]
    public void SetAvailability_DisablesProduct()
    {
        var food = new Food(1, "Burger", 5m, 1, false);

        food.SetAvailability(false);

        Assert.False(food.IsAvailable);
    }

    // Inheritance ve Polymorphism test edilir.
    [Fact]
    public void MenuItems_SupportPolymorphism()
    {
        MenuItem[] items =
        {
            new Food(1, "Burger", 5m, 1, false),
            new Drink(2, "Cola", 2m, 2, 330),
            new Dessert(3, "Cake", 4m, 3, true),
        };

        var descriptions = items.Select(item => item.GetDescription()).ToList();

        Assert.Equal(3, descriptions.Count);
        Assert.All(descriptions, description =>
            Assert.False(string.IsNullOrWhiteSpace(description))
        );

        Assert.Equal(3, descriptions.Distinct().Count());
    }
}
