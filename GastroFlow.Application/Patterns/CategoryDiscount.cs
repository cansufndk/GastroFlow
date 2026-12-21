using GastroFlow.Domain.Interfaces;
using GastroFlow.Domain.Models;

namespace GastroFlow.Application.Patterns;

// Sadece belirli bir kategorideki ürünlere indirim uygular.
// Örneğin: İçeceklerde %20 indirim.
public class CategoryDiscount : IDiscountStrategy
{
    public int CategoryId { get; }
    public decimal Percentage { get; }

    public string Name => $"Category Discount ({Percentage}%)";

    public CategoryDiscount(int categoryId, decimal percentage)
    {
        if (categoryId <= 0)
            throw new ArgumentException("Invalid category ID.");

        if (percentage < 0 || percentage > 100)
            throw new ArgumentException("Discount must be between 0 and 100.");

        CategoryId = categoryId;
        Percentage = percentage;
    }

    public decimal CalculateDiscount(Order order)
    {
        // Sadece seçilen kategoriye ait ürünleri filtreler.
        decimal categoryTotal = order
            .Items.Where(item => item.CategoryId == CategoryId)
            .Sum(item => item.TotalPrice);

        // İndirimi yalnızca kategori toplamına uygular.
        return Math.Round(categoryTotal * Percentage / 100m, 2, MidpointRounding.AwayFromZero);
    }
}
