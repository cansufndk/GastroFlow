using GastroFlow.Domain.Enums;
using GastroFlow.Domain.Models;

namespace GastroFlow.Persistence.DTOs;

// Siparişin tüm kalıcı verilerini temsil eder.
public class OrderDto
{
    public int Id { get; set; }
    public int TableNumber { get; set; }
    public DateTime CreatedAt { get; set; }
    public OrderStatus Status { get; set; }

    public string DiscountName { get; set; } = "No Discount";

    public decimal DiscountAmount { get; set; }

    public List<OrderItemDto> Items { get; set; } = new();

    // Siparişi JSON formatına uygun hale getirir.
    public static OrderDto FromDomain(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            TableNumber = order.TableNumber,
            CreatedAt = order.CreatedAt,
            Status = order.Status,
            DiscountName = order.DiscountName,
            DiscountAmount = order.DiscountAmount,

            // Siparişteki tüm ürünleri DTO'ya dönüştürür.
            Items = order.Items.Select(OrderItemDto.FromDomain).ToList(),
        };
    }

    // JSON verilerinden siparişi yeniden oluşturur.
    public Order ToDomain()
    {
        return new Order(
            Id,
            TableNumber,
            CreatedAt,
            Status,
            Items.Select(item => item.ToDomain()),
            DiscountName,
            DiscountAmount
        );
    }
}
