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

    // Uygulanan indirimin adı ve tutarı.
    public string DiscountName { get; private set; } = "No Discount";

    public decimal DiscountAmount { get; private set; }

    // Sipariş ürünlerine sadece okunabilir erişim sağlar.
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

    // İndirim uygulanmadan önceki toplam fiyat.
    public decimal Subtotal => _items.Sum(item => item.TotalPrice);

    // İndirim uygulandıktan sonraki toplam fiyat.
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

    // Geçmiş siparişleri JSON'dan geri yükler.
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

        // Ürünler değiştiğinde eski indirim geçersiz olur.
        ResetDiscount();
    }

    // Siparişten ürün kaldırır.

    public void RemoveItem(int menuItemId)
    {
        EnsureEditable();

        // Silinecek ürüne ait kayıtları bulur.
        int matchingCount = _items.Count(item => item.MenuItemId == menuItemId);

        if (matchingCount == 0)
            throw new KeyNotFoundException("Order item not found.");

        // Hazırlanan siparişin tamamen boşalmasını engeller.
        if (Status == OrderStatus.Preparing && matchingCount == _items.Count)
        {
            throw new InvalidOperationException("A preparing order cannot be empty.");
        }

        _items.RemoveAll(item => item.MenuItemId == menuItemId);

        // Sipariş içeriği değiştiği için indirim sıfırlanır.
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

    // İndirim tutarının geçerli olup olmadığını kontrol eder.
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

    // Siparişi hazırlanmaya başlatır.
    public void StartPreparing()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be prepared.");

        EnsureNotEmpty();

        Status = OrderStatus.Preparing;
    }

    // Siparişi tamamlar ve değişikliklere kapatır.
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

    // Boş siparişlerin tamamlanmasını engeller.
    private void EnsureNotEmpty()
    {
        if (_items.Count == 0)
            throw new InvalidOperationException("Order must contain at least one item.");
    }
}
