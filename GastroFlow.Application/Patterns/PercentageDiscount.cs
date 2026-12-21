using GastroFlow.Domain.Interfaces;
using GastroFlow.Domain.Models;

namespace GastroFlow.Application.Patterns;

// Siparişin tamamına yüzdelik indirim uygular.
public class PercentageDiscount : IDiscountStrategy
{
    public string Name => $"Percentage Discount ({Percentage}%)";

    public decimal Percentage { get; }

    public PercentageDiscount(decimal percentage)
    {
        // İndirim oranı 0 ile 100 arasında olmalıdır.
        if (percentage < 0 || percentage > 100)
            throw new ArgumentException("Discount must be between 0 and 100.");

        Percentage = percentage;
    }

    public decimal CalculateDiscount(Order order)
    {
        // Toplam fiyat üzerinden indirim tutarını hesaplar.
        return Math.Round(order.Subtotal * Percentage / 100m, 2, MidpointRounding.AwayFromZero);
    }
}
