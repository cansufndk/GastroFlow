using GastroFlow.Domain.Interfaces;
using GastroFlow.Domain.Models;

namespace GastroFlow.Application.Services;

// Saklanan kayıtlar arasındaki ilişkileri doğrular.
public class DataIntegrityService
{
    private readonly IRepository<Category> _categories;
    private readonly IRepository<MenuItem> _menuItems;
    private readonly IRepository<Order> _orders;

    public DataIntegrityService(
        IRepository<Category> categories,
        IRepository<MenuItem> menuItems,
        IRepository<Order> orders
    )
    {
        _categories = categories;
        _menuItems = menuItems;
        _orders = orders;
    }

    // Bütün veri kümelerini ve ilişkilerini kontrol eder.
    public void Validate()
    {
        var categories = _categories.GetAll();
        var menuItems = _menuItems.GetAll();
        var orders = _orders.GetAll();

        // HashSet kullanarak hızlı ID kontrolü yapılır.
        var categoryIds = categories.Select(category => category.Id).ToHashSet();

        var menuItemIds = menuItems.Select(item => item.Id).ToHashSet();

        // Tekrarlanan kategori isimlerini kontrol eder.
        bool duplicateCategoryName = categories
            .GroupBy(category => category.Name, StringComparer.OrdinalIgnoreCase)
            .Any(group => group.Count() > 1);

        if (duplicateCategoryName)
            throw new InvalidDataException("Duplicate category names detected.");

        // Her menü ürününün geçerli bir kategorisi olmalıdır.
        foreach (var item in menuItems)
        {
            if (!categoryIds.Contains(item.CategoryId))
            {
                throw new InvalidDataException($"Menu item {item.Id} has an invalid category.");
            }
        }

        // Siparişlerdeki ürün ve kategori ilişkilerini kontrol eder.
        foreach (var order in orders)
        {
            foreach (var item in order.Items)
            {
                if (!menuItemIds.Contains(item.MenuItemId))
                {
                    throw new InvalidDataException(
                        $"Order {order.Id} contains an invalid menu item."
                    );
                }

                if (!categoryIds.Contains(item.CategoryId))
                {
                    throw new InvalidDataException(
                        $"Order {order.Id} contains an invalid category."
                    );
                }
            }
        }
    }
}
