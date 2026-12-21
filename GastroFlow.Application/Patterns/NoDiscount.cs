using GastroFlow.Domain.Interfaces;
using GastroFlow.Domain.Models;

namespace GastroFlow.Application.Patterns;

// İndirim uygulanmayan normal siparişleri temsil eder.
public class NoDiscount : IDiscountStrategy
{
    public string Name => "No Discount";

    public decimal CalculateDiscount(Order order)
    {
        return 0m;
    }
}
