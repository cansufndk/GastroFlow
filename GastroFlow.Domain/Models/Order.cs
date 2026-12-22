using GastroFlow.Domain.Enums;

namespace GastroFlow.Domain.Models;

// Restoran siparişlerini ve sipariş kurallarını yönetir.
public class Order
{
    private readonly List<OrderItem> _items = new();

    public int Id { get; }
    public int TableNumber { get; }
    public DateTime CreatedAt { get; }
    public OrderStatus Status { get; private set; }

    public string DiscountName { get; private set; } = "No Discount";
    public decimal DiscountAmount { get; private set; }

    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

    public decimal Subtotal => _items.Sum(item => item.TotalPrice);

    public decimal Total => Subtotal - DiscountAmount;

    // Yeni sipariş oluşturur.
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

    // Geçmiş siparişleri JSON dosyasından geri yükler.
    public Order(
        int id,
        int tableNumber,
        DateTime createdAt,
        OrderStatus status,
        IEnumerable<OrderItem> items,
        string discountName,
        decimal discountAmount
    )
        : this(id, tableNumber)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentException("Invalid order status.");

        if (createdAt == default)
            throw new ArgumentException("Invalid order date.");

        CreatedAt = createdAt;

        _items.AddRange(items);

        if (_items.Any(item => item is null))
            throw new ArgumentException("Invalid order items.");

        if (status == OrderStatus.Completed || status == OrderStatus.Preparing)
        {
            EnsureNotEmpty();
        }

        ValidateDiscount(discountName, discountAmount);

        Status = status;
        DiscountName = discountName;
        DiscountAmount = discountAmount;
    }

    // Siparişe ürün ekler.
    public void AddItem(MenuItem menuItem, int quantity)
    {
        EnsureEditable();

        ArgumentNullException.ThrowIfNull(menuItem);

        _items.Add(new OrderItem(menuItem, quantity));

        ResetDiscount();
    }

    // Ürünün miktarını bir adet azaltır.
    public void DecreaseItemQuantity(int menuItemId)
    {
        EnsureEditable();

        int index = _items.FindLastIndex(item => item.MenuItemId == menuItemId);

        if (index < 0)
            throw new KeyNotFoundException("Order item not found.");

        var item = _items[index];

        // Hazırlanan siparişin tamamen boşalmasını engeller.
        if (Status == OrderStatus.Preparing && _items.Count == 1 && item.Quantity == 1)
        {
            throw new InvalidOperationException("A preparing order cannot be empty.");
        }

        if (item.Quantity == 1)
        {
            _items.RemoveAt(index);
        }
        else
        {
            // Ürünün sipariş anındaki fiyatını ve bilgilerini korur.
            _items[index] = new OrderItem(
                item.MenuItemId,
                item.Name,
                item.CategoryId,
                item.UnitPrice,
                item.Quantity - 1
            );
        }

        ResetDiscount();
    }

    // Ürüne ait bütün kayıtları siparişten kaldırır.
    public void RemoveItem(int menuItemId)
    {
        EnsureEditable();

        int matchingCount = _items.Count(item => item.MenuItemId == menuItemId);

        if (matchingCount == 0)
            throw new KeyNotFoundException("Order item not found.");

        if (Status == OrderStatus.Preparing && matchingCount == _items.Count)
        {
            throw new InvalidOperationException("A preparing order cannot be empty.");
        }

        _items.RemoveAll(item => item.MenuItemId == menuItemId);

        ResetDiscount();
    }

    // Hesaplanan indirimi siparişe kaydeder.
    public void ApplyDiscount(string name, decimal amount)
    {
        EnsureEditable();

        ValidateDiscount(name, amount);

        DiscountName = name;
        DiscountAmount = amount;
    }

    // İndirim tutarının geçerliliğini kontrol eder.
    private void ValidateDiscount(string name, decimal amount)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Discount name is required.");

        if (amount < 0 || amount > Subtotal)
            throw new ArgumentException("Invalid discount amount.");
    }

    // Sipariş içeriği değiştiğinde indirimi sıfırlar.
    private void ResetDiscount()
    {
        DiscountName = "No Discount";
        DiscountAmount = 0m;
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

    // Tamamlanan ve iptal edilen siparişleri korur.
    private void EnsureEditable()
    {
        if (Status == OrderStatus.Completed || Status == OrderStatus.Cancelled)
        {
            throw new InvalidOperationException("This order cannot be modified.");
        }
    }

    // Boş siparişlerin hazırlanmasını ve tamamlanmasını engeller.
    private void EnsureNotEmpty()
    {
        if (_items.Count == 0)
            throw new InvalidOperationException("Order must contain at least one item.");
    }
}
