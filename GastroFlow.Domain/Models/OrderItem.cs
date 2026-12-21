namespace GastroFlow.Domain.Models;

// Sipariş içerisindeki bir ürün satırını temsil eder.
public class OrderItem
{
    public int MenuItemId { get; }
    public string Name { get; }
    public int CategoryId { get; }
    public decimal UnitPrice { get; }
    public int Quantity { get; }

    // Ürün fiyatı ile miktarını çarpar.
    public decimal TotalPrice => UnitPrice * Quantity;

    // Yeni siparişe ürün eklemek için kullanılan constructor.
    public OrderItem(MenuItem menuItem, int quantity)
        : this(menuItem.Id, menuItem.Name, menuItem.CategoryId, menuItem.Price, quantity)
    {
        if (!menuItem.IsAvailable)
            throw new InvalidOperationException("This item is not available.");
    }

    // JSON'dan geçmiş siparişleri geri yüklemek için
    // kullanılan ikinci constructor.
    public OrderItem(int menuItemId, string name, int categoryId, decimal unitPrice, int quantity)
    {
        if (menuItemId <= 0 || categoryId <= 0)
            throw new ArgumentException("Invalid ID.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");

        if (unitPrice <= 0)
            throw new ArgumentException("Invalid price.");

        if (quantity <= 0)
            throw new ArgumentException("Invalid quantity.");

        MenuItemId = menuItemId;
        Name = name;
        CategoryId = categoryId;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }
}
