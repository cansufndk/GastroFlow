using GastroFlow.Domain.Interfaces;
using GastroFlow.Domain.Models;

namespace GastroFlow.Application.Services;

// Kategori yönetimi ve kategori iş kurallarından sorumludur.
public class CategoryService
{
    private readonly IRepository<Category> _categories;
    private readonly IRepository<MenuItem> _menuItems;
    private readonly IRepository<Order> _orders;

    // Dependency Injection:
    // Repository nesneleri dışarıdan alınır.
    public CategoryService(
        IRepository<Category> categories,
        IRepository<MenuItem> menuItems,
        IRepository<Order> orders
    )
    {
        _categories = categories;
        _menuItems = menuItems;
        _orders = orders;
    }

    // Tüm kategorileri alfabetik olarak listeler.
    public IReadOnlyList<Category> GetAll()
    {
        return _categories.GetAll().OrderBy(category => category.Name).ToList().AsReadOnly();
    }

    // ID üzerinden kategori arar.
    public Category? GetById(int id)
    {
        return _categories.GetById(id);
    }

    // Kategori adına göre arama yapar.
    public IReadOnlyList<Category> Search(string text)
    {
        return GetAll()
            .Where(category => category.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    // Yeni kategori oluşturur.
    public void Create(int id, string name)
    {
        var category = new Category(id, name);

        EnsureUniqueName(category.Name);

        _categories.Add(category);
    }

    // Mevcut kategorinin adını günceller.
    public void Update(int id, string name)
    {
        var category = _categories.GetById(id)
            ?? throw new KeyNotFoundException("Category not found.");

        category.UpdateName(name);

        EnsureUniqueName(category.Name, id);

        _categories.Update(category);
    }

    // Kategori silme işlemini gerçekleştirir.
    public void Delete(int id)
    {
        // Menüde kullanılan kategoriler silinemez.
        bool usedByMenu = _menuItems.GetAll().Any(item => item.CategoryId == id);

        // Geçmiş siparişlerdeki kategori ilişkileri korunur.
        bool usedByOrders = _orders
            .GetAll()
            .Any(order => order.Items.Any(item => item.CategoryId == id));

        if (usedByMenu || usedByOrders)
            throw new InvalidOperationException("Category is currently in use.");

        _categories.Delete(id);
    }

    // Aynı isimde birden fazla kategori oluşturulmasını engeller.
    private void EnsureUniqueName(string name, int? excludedId = null)
    {
        bool exists = _categories
            .GetAll()
            .Any(category =>
                category.Id != excludedId
                && category.Name.Equals(name, StringComparison.OrdinalIgnoreCase)
            );

        if (exists)
            throw new InvalidOperationException("Category name already exists.");
    }
}
