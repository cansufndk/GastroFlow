using GastroFlow.Domain.Models;

namespace GastroFlow.Domain.Interfaces;

// Strategy Pattern:
// Farklı indirim algoritmaları için ortak sözleşme oluşturur.
public interface IDiscountStrategy
{
    string Name { get; }

    // Sipariş üzerinden indirim tutarını hesaplar.
    decimal CalculateDiscount(Order order);
}
