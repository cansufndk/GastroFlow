using GastroFlow.Domain.Enums;
using GastroFlow.Domain.Interfaces;
using GastroFlow.Domain.Models;

namespace GastroFlow.Application.Services;

// Sipariş oluşturma, güncelleme, indirim ve durum
// değiştirme işlemlerini yönetir.
public class OrderService
{
    private readonly IRepository<Order> _orders;
    private readonly IRepository<MenuItem> _menuItems;
    private readonly OrderPricingService _pricingService;

    // Dependency Injection:
    // Gerekli repository ve servisleri dışarıdan alır.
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

    // Tüm siparişleri en yeni siparişten başlayarak listeler.
    public IReadOnlyList<Order> GetAll()
    {
        return _orders.GetAll().OrderByDescending(order => order.CreatedAt).ToList().AsReadOnly();
    }

    // ID üzerinden sipariş arar.
    public Order? GetById(int id)
    {
        return _orders.GetById(id);
    }

    // Siparişleri durumlarına göre filtreler.
    public IReadOnlyList<Order> FilterByStatus(OrderStatus status)
    {
        return GetAll().Where(order => order.Status == status).ToList().AsReadOnly();
    }

    // Belirli bir masaya ait siparişleri getirir.
    public IReadOnlyList<Order> SearchByTable(int tableNumber)
    {
        return GetAll().Where(order => order.TableNumber == tableNumber).ToList().AsReadOnly();
    }

    // Yeni sipariş oluşturur ve JSON'a kaydeder.
    public Order Create(int id, int tableNumber)
    {
        var order = new Order(id, tableNumber);

        _orders.Add(order);

        return order;
    }

    // Menüden seçilen ürünü siparişe ekler.
    public void AddItem(int orderId, int menuItemId, int quantity)
    {
        var order = GetRequiredOrder(orderId);

        var menuItem = _menuItems.GetById(menuItemId)
            ?? throw new KeyNotFoundException("Menu item not found.");

        // Domain sınıfı ürün ve miktar kontrolünü yapar.
        order.AddItem(menuItem, quantity);

        _orders.Update(order);
    }

    // Siparişten ürün kaldırır.
    public void RemoveItem(int orderId, int menuItemId)
    {
        var order = GetRequiredOrder(orderId);

        order.RemoveItem(menuItemId);

        _orders.Update(order);
    }

    // Strategy Pattern:
    // Seçilen indirim algoritmasını siparişe uygular.
    public void ApplyDiscount(int orderId, IDiscountStrategy strategy)
    {
        var order = GetRequiredOrder(orderId);

        _pricingService.ApplyDiscount(order, strategy);

        _orders.Update(order);
    }

    // Siparişi hazırlanıyor durumuna geçirir.
    public void StartPreparing(int orderId)
    {
        var order = GetRequiredOrder(orderId);

        order.StartPreparing();

        _orders.Update(order);
    }

    // Siparişi tamamlar ve kaydeder.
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

    // Tekrarlanan sipariş arama kodunu önler.
    // Sipariş bulunamazsa hata fırlatır.
    private Order GetRequiredOrder(int id)
    {
        return _orders.GetById(id) ?? throw new KeyNotFoundException("Order not found.");
    }
}
