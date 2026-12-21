using GastroFlow.Domain.Models;

namespace GastroFlow.Persistence.DTOs;

// Sipariş ürünlerinin JSON formatındaki karşılığı.
public class OrderItemDto
{
    public int MenuItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }

    // Domain nesnesini DTO nesnesine dönüştürür.
    public static OrderItemDto FromDomain(OrderItem item)
    {
        return new OrderItemDto
        {
            MenuItemId = item.MenuItemId,
            Name = item.Name,
            CategoryId = item.CategoryId,
            UnitPrice = item.UnitPrice,
            Quantity = item.Quantity,
        };
    }

    // JSON verisinden gerçek sipariş ürününü oluşturur.
    public OrderItem ToDomain()
    {
        return new OrderItem(MenuItemId, Name, CategoryId, UnitPrice, Quantity);
    }
}
