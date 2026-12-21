using GastroFlow.Domain.Models;

namespace GastroFlow.Persistence.DTOs;

// Farklı menü ürünlerinin JSON verilerini temsil eder.
public class MenuItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
    public bool IsAvailable { get; set; }

    // Nesnenin gerçek sınıf türünü saklar.
    public string Type { get; set; } = string.Empty;

    // Alt sınıflara özel özellikler.
    public bool IsVegetarian { get; set; }
    public int VolumeMl { get; set; }
    public bool ContainsSugar { get; set; }

    // Domain nesnesini JSON için DTO nesnesine dönüştürür.
    public static MenuItemDto FromDomain(MenuItem item)
    {
        return new MenuItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Price = item.Price,
            CategoryId = item.CategoryId,
            IsAvailable = item.IsAvailable,

            Type = item.GetType().Name,

            IsVegetarian = item is Food food && food.IsVegetarian,

            VolumeMl = item is Drink drink ? drink.VolumeMl : 0,

            ContainsSugar = item is Dessert dessert && dessert.ContainsSugar,
        };
    }

    // Saklanan tür bilgisine göre gerçek nesneyi oluşturur.
    public MenuItem ToDomain()
    {
        MenuItem item = Type switch
        {
            nameof(Food) => new Food(Id, Name, Price, CategoryId, IsVegetarian),

            nameof(Drink) => new Drink(Id, Name, Price, CategoryId, VolumeMl),

            nameof(Dessert) => new Dessert(Id, Name, Price, CategoryId, ContainsSugar),

            _ => throw new InvalidDataException("Unknown menu item type."),
        };

        // Ürünün satış durumunu geri yükler.
        item.SetAvailability(IsAvailable);

        return item;
    }
}
