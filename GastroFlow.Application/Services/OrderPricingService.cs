using GastroFlow.Domain.Interfaces;
using GastroFlow.Domain.Models;

namespace GastroFlow.Application.Services;

// Siparişin indirimli fiyatını hesaplayan servis.
public class OrderPricingService
{
    // Polymorphism:
    // Hangi indirim sınıfının kullanıldığını bilmek zorunda değildir.
    public decimal CalculateDiscount(Order order, IDiscountStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(strategy);

        decimal discount = strategy.CalculateDiscount(order);

        // Geçersiz indirim tutarlarını engeller.
        if (discount < 0 || discount > order.Subtotal)
            throw new InvalidOperationException("Invalid discount amount.");

        return discount;
    }

    // İndirim uygulandıktan sonraki toplam fiyatı hesaplar.
    public decimal CalculateTotal(Order order, IDiscountStrategy strategy)
    {
        return order.Subtotal - CalculateDiscount(order, strategy);
    }
}
