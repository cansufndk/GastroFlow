using GastroFlow.Domain.Enums;
using GastroFlow.Domain.Interfaces;
using GastroFlow.Domain.Models;

namespace GastroFlow.Application.Services;

// Sipariş işlemlerini ve kayıt yönetimini gerçekleştirir.
public class OrderService
{
    private readonly IRepository<Order> _orders;
    private readonly IRepository<MenuItem> _menuItems;
    private readonly OrderPricingService _pricingService;

    private static readonly object CreateLock = new();

    // Gerekli servisleri Dependency Injection ile alır.
    public OrderService(
        IRepository<Order> orders,
        IRepository<MenuItem> menuItems,
        OrderPricingService pricingService
    )
    {
        _orders = orders;
        _menuItems = menuItems;
        _pricingService = pricingService;
    }

    // Siparişleri en yeniden en eskiye sıralar.
    public IReadOnlyList<Order> GetAll()
    {
        return _orders.GetAll().OrderByDescending(order => order.CreatedAt).ToList().AsReadOnly();
    }

    public Order? GetById(int id)
    {
        return _orders.GetById(id);
    }

    // Siparişleri durumlarına göre filtreler.
    public IReadOnlyList<Order> FilterByStatus(OrderStatus status)
    {
        return GetAll().Where(order => order.Status == status).ToList().AsReadOnly();
    }

    // Masa numarasına göre siparişleri arar.
    public IReadOnlyList<Order> SearchByTable(int tableNumber)
    {
        return GetAll().Where(order => order.TableNumber == tableNumber).ToList().AsReadOnly();
    }

    // Mevcut sipariş oluşturma metodunu korur.
    public Order Create(int id, int tableNumber)
    {
        lock (CreateLock)
        {
            var order = new Order(id, tableNumber);

            _orders.Add(order);

            return order;
        }
    }

    // Otomatik ID ile boş sipariş oluşturur.
    public Order Create(int tableNumber)
    {
        lock (CreateLock)
        {
            var orders = _orders.GetAll();

            int nextId = orders.Count == 0 ? 1 : checked(orders.Max(order => order.Id) + 1);

            return Create(nextId, tableNumber);
        }
    }

    // İlk ürün seçildiğinde siparişi otomatik oluşturur.
    public Order CreateWithItem(int tableNumber, int menuItemId)
    {
        lock (CreateLock)
        {
            var orders = _orders.GetAll();

            int nextId = orders.Count == 0 ? 1 : checked(orders.Max(order => order.Id) + 1);

            var menuItem = _menuItems.GetById(menuItemId)
                ?? throw new KeyNotFoundException("Menu item not found.");

            var order = new Order(nextId, tableNumber);

            order.AddItem(menuItem, 1);

            _orders.Add(order);

            return order;
        }
    }

    // Siparişe ürün ekler.
    public void AddItem(int orderId, int menuItemId, int quantity)
    {
        var order = GetRequiredOrder(orderId);

        var menuItem = _menuItems.GetById(menuItemId)
            ?? throw new KeyNotFoundException("Menu item not found.");

        order.AddItem(menuItem, quantity);

        _orders.Update(order);
    }

    // Ürün miktarını bir adet azaltır.
    public void DecreaseItemQuantity(int orderId, int menuItemId)
    {
        var order = GetRequiredOrder(orderId);

        order.DecreaseItemQuantity(menuItemId);

        _orders.Update(order);
    }

    // Ürünü siparişten tamamen kaldırır.
    public void RemoveItem(int orderId, int menuItemId)
    {
        var order = GetRequiredOrder(orderId);

        order.RemoveItem(menuItemId);

        _orders.Update(order);
    }

    // Strategy Pattern ile seçilen indirimi uygular.
    public void ApplyDiscount(int orderId, IDiscountStrategy strategy)
    {
        var order = GetRequiredOrder(orderId);

        _pricingService.ApplyDiscount(order, strategy);

        _orders.Update(order);
    }

    // Siparişi mutfağa gönderilmiş olarak işaretler.
    public void StartPreparing(int orderId)
    {
        var order = GetRequiredOrder(orderId);

        order.StartPreparing();

        _orders.Update(order);
    }

    // Siparişi tamamlar.
    public void Complete(int orderId)
    {
        var order = GetRequiredOrder(orderId);

        order.Complete();

        _orders.Update(order);
    }

    // Siparişi iptal eder.
    public void Cancel(int orderId)
    {
        var order = GetRequiredOrder(orderId);

        order.Cancel();

        _orders.Update(order);
    }

    // Sipariş bulunamazsa hata fırlatır.
    private Order GetRequiredOrder(int id)
    {
        return _orders.GetById(id) ?? throw new KeyNotFoundException("Order not found.");
    }
}
