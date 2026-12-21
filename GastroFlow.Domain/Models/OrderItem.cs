namespace GastroFlow.Domain.Models;

// Sipariş içerisindeki tek bir ürün satırını temsil eder.
// Örneğin: 2 adet hamburger.
public class OrderItem
{
    public int MenuItemId { get; }
    public string Name { get; }
    public int CategoryId { get; }
    public decimal UnitPrice { get; }
    public int Quantity { get; }

    // Toplam fiyat otomatik hesaplanır.
    public decimal TotalPrice => UnitPrice * Quantity;

    public OrderItem(MenuItem menuItem, int quantity)
    {
        ArgumentNullException.ThrowIfNull(menuItem);

        // Satışa kapalı ürün siparişe eklenemez.
        if (!menuItem.IsAvailable)
            throw new InvalidOperationException("This item is not available.");

        // Sipariş miktarı pozitif olmalıdır.
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.");

        MenuItemId = menuItem.Id;
        Name = menuItem.Name;
        CategoryId = menuItem.CategoryId;

        // Ürünün sipariş anındaki fiyatı saklanır.
        // Menü fiyatı sonradan değişse bile eski sipariş etkilenmez.
        UnitPrice = menuItem.Price;

        Quantity = quantity;
    }
}
