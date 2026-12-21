using GastroFlow.Domain.Enums;

namespace GastroFlow.Domain.Models;

// Bir restoran siparişini temsil eder.
public class Order
{
    // Composition (Bileşim):
    // Sipariş kendi ürün satırlarını yönetir.
    private readonly List<OrderItem> _items = new();

    public int Id { get; }
    public int TableNumber { get; }
    public DateTime CreatedAt { get; }
    public OrderStatus Status { get; private set; }

    // Encapsulation:
    // Liste dışarıdan doğrudan değiştirilemez.
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

    // Siparişteki tüm ürünlerin toplam fiyatı.
    public decimal Subtotal => _items.Sum(item => item.TotalPrice);

    public Order(int id, int tableNumber)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid order ID.");

        if (tableNumber <= 0)
            throw new ArgumentException("Invalid table number.");

        Id = id;
        TableNumber = tableNumber;
        CreatedAt = DateTime.UtcNow;
        Status = OrderStatus.Pending;
    }

    // Siparişe yeni ürün ekler.
    public void AddItem(MenuItem menuItem, int quantity)
    {
        EnsureEditable();

        _items.Add(new OrderItem(menuItem, quantity));
    }

    // Siparişten belirtilen ürünün tüm satırlarını kaldırır.
    public void RemoveItem(int menuItemId)
    {
        EnsureEditable();

        int removed = _items.RemoveAll(item => item.MenuItemId == menuItemId);

        if (removed == 0)
            throw new InvalidOperationException("Item not found in order.");
    }

    // Siparişi hazırlanıyor durumuna geçirir.
    public void StartPreparing()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be prepared.");

        EnsureNotEmpty();

        Status = OrderStatus.Preparing;
    }

    // Siparişi tamamlar.
    public void Complete()
    {
        if (Status != OrderStatus.Preparing)
            throw new InvalidOperationException("Order must be preparing.");

        EnsureNotEmpty();

        Status = OrderStatus.Completed;
    }

    // Siparişi iptal eder.
    public void Cancel()
    {
        EnsureEditable();

        Status = OrderStatus.Cancelled;
    }

    // Business Rule:
    // Tamamlanan veya iptal edilen sipariş değiştirilemez.
    private void EnsureEditable()
    {
        if (Status == OrderStatus.Completed || Status == OrderStatus.Cancelled)
        {
            throw new InvalidOperationException("This order cannot be modified.");
        }
    }

    // Business Rule:
    // Boş sipariş hazırlanamaz veya tamamlanamaz.
    private void EnsureNotEmpty()
    {
        if (_items.Count == 0)
            throw new InvalidOperationException("Order must contain at least one item.");
    }
}
