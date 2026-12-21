using GastroFlow.Domain.Interfaces;
using GastroFlow.Domain.Models;

namespace GastroFlow.Application.Services;

// Menü ürünlerinin yönetiminden sorumludur.
public class MenuService
{
    private readonly IRepository<MenuItem> _menuItems;
    private readonly IRepository<Category> _categories;
    private readonly IRepository<Order> _orders;

    public MenuService(
        IRepository<MenuItem> menuItems,
        IRepository<Category> categories,
        IRepository<Order> orders
    )
    {
        _menuItems = menuItems;
        _categories = categories;
        _orders = orders;
    }

    // Tüm menü ürünlerini getirir.
    public IReadOnlyList<MenuItem> GetAll()
    {
        return _menuItems.GetAll();
    }

    // ID üzerinden ürün arar.
    public MenuItem? GetById(int id)
    {
        return _menuItems.GetById(id);
    }

    // Ürün adına göre arama yapar.
    public IReadOnlyList<MenuItem> Search(string text)
    {
        return GetAll()
            .Where(item => item.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    // Ürünleri kategorilerine göre filtreler.
    public IReadOnlyList<MenuItem> FilterByCategory(int categoryId)
    {
        return GetAll().Where(item => item.CategoryId == categoryId).ToList().AsReadOnly();
    }

    // Ürünleri fiyatlarına göre sıralar.
    public IReadOnlyList<MenuItem> SortByPrice(bool ascending = true)
    {
        var items = GetAll();

        return (
            ascending
                ? items.OrderBy(item => item.Price)
                : items.OrderByDescending(item => item.Price)
        )
            .ToList()
            .AsReadOnly();
    }

    // Yeni menü ürünü ekler.
    public void Create(MenuItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        EnsureCategoryExists(item.CategoryId);

        _menuItems.Add(item);
    }

    // Menü ürününü günceller.
    public void Update(MenuItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        EnsureCategoryExists(item.CategoryId);

        _menuItems.Update(item);
    }

    // Ürünü siler.
    public void Delete(int id)
    {
        // Sipariş geçmişinde bulunan ürünler silinemez.
        bool usedByOrders = _orders
            .GetAll()
            .Any(order => order.Items.Any(item => item.MenuItemId == id));

        if (usedByOrders)
            throw new InvalidOperationException(
                "Item exists in order history. Disable it instead."
            );

        _menuItems.Delete(id);
    }

    // Ürünün satış durumunu değiştirir.
    public void SetAvailability(int id, bool available)
    {
        var item = _menuItems.GetById(id) ?? throw new KeyNotFoundException("Menu item not found.");

        item.SetAvailability(available);

        _menuItems.Update(item);
    }

    // Geçersiz kategoriye ürün eklenmesini engeller.
    private void EnsureCategoryExists(int categoryId)
    {
        if (_categories.GetById(categoryId) is null)
            throw new KeyNotFoundException("Category not found.");
    }
}
