using GastroFlow.Application.Patterns;
using GastroFlow.Application.Services;
using GastroFlow.Domain.Enums;
using GastroFlow.Domain.Interfaces;
using GastroFlow.Domain.Models;
using GastroFlow.Persistence.DTOs;
using GastroFlow.Persistence.Repositories;
using Xunit;

namespace GastroFlow.OOP.Tests;

public class ApplicationServiceTests : IDisposable
{
    private readonly string _dataDirectory;

    private readonly CategoryService _categories;
    private readonly MenuService _menu;
    private readonly OrderService _orders;
    private readonly ReportService _reports;
    private readonly DataIntegrityService _integrity;

    public ApplicationServiceTests()
    {
        // Her test için bağımsız veri klasörü oluşturulur.
        _dataDirectory = Path.Combine(
            Path.GetTempPath(),
            "GastroFlowServiceTests",
            Guid.NewGuid().ToString()
        );

        // Gerçek JSON repository nesneleri oluşturulur.
        IRepository<Category> categoryRepository = new MappedRepository<Category, CategoryDto>(
            new JsonRepository<CategoryDto>(_dataDirectory, "categories.json", dto => dto.Id),
            CategoryDto.FromDomain,
            dto => dto.ToDomain()
        );

        IRepository<MenuItem> menuRepository = new MappedRepository<MenuItem, MenuItemDto>(
            new JsonRepository<MenuItemDto>(_dataDirectory, "menu.json", dto => dto.Id),
            MenuItemDto.FromDomain,
            dto => dto.ToDomain()
        );

        IRepository<Order> orderRepository = new MappedRepository<Order, OrderDto>(
            new JsonRepository<OrderDto>(_dataDirectory, "orders.json", dto => dto.Id),
            OrderDto.FromDomain,
            dto => dto.ToDomain()
        );

        // Uygulama servisleri hazırlanır.
        _categories = new CategoryService(categoryRepository, menuRepository, orderRepository);

        _menu = new MenuService(menuRepository, categoryRepository, orderRepository);

        _orders = new OrderService(orderRepository, menuRepository, new OrderPricingService());

        _reports = new ReportService(orderRepository, categoryRepository);

        _integrity = new DataIntegrityService(categoryRepository, menuRepository, orderRepository);
    }

    // Testlerde kullanılacak örnek restoran verileri.
    private void SeedMenu()
    {
        _categories.Create(1, "Food");
        _categories.Create(2, "Drinks");

        _menu.Create(new Food(1, "Pizza", 10m, 1, false));

        _menu.Create(new Drink(2, "Cola", 2m, 2, 330));

        _menu.Create(new Food(3, "Burger", 5m, 1, false));
    }

    // Kategori oluşturma işlemini test eder.
    [Fact]
    public void CategoryService_CreatesCategory()
    {
        _categories.Create(1, "Food");

        var category = _categories.GetById(1);

        Assert.NotNull(category);
        Assert.Equal("Food", category.Name);
    }

    // Aynı kategori adı tekrar kullanılamaz.
    [Fact]
    public void CategoryService_RejectsDuplicateName()
    {
        _categories.Create(1, "Food");

        Assert.Throws<InvalidOperationException>(() => _categories.Create(2, "food"));

        Assert.Single(_categories.GetAll());
    }

    // Kategori güncelleme işlemini test eder.
    [Fact]
    public void CategoryService_UpdatesCategory()
    {
        _categories.Create(1, "Food");

        _categories.Update(1, "Main Courses");

        Assert.Equal("Main Courses", _categories.GetById(1)?.Name);
    }

    // Kullanılmayan kategori silinebilir.
    [Fact]
    public void CategoryService_DeletesUnusedCategory()
    {
        _categories.Create(1, "Food");

        _categories.Delete(1);

        Assert.Empty(_categories.GetAll());
    }

    // Ürün içeren kategori silinemez.
    [Fact]
    public void CategoryService_RejectsReferencedCategory()
    {
        SeedMenu();

        Assert.Throws<InvalidOperationException>(() => _categories.Delete(1));

        Assert.NotNull(_categories.GetById(1));
    }

    // Geçersiz kategoriye ürün eklenemez.
    [Fact]
    public void MenuService_RejectsMissingCategory()
    {
        var food = new Food(1, "Pizza", 10m, 99, false);

        Assert.ThrowsAny<Exception>(() => _menu.Create(food));

        Assert.Empty(_menu.GetAll());
    }

    // Ürün adı üzerinden arama yapılabilir.
    [Fact]
    public void MenuService_SearchesByName()
    {
        SeedMenu();

        var result = _menu.Search("pizza");

        var item = Assert.Single(result);

        Assert.Equal(1, item.Id);
    }

    // Ürünler kategoriye göre filtrelenebilir.
    [Fact]
    public void MenuService_FiltersByCategory()
    {
        SeedMenu();

        var result = _menu.FilterByCategory(1);

        Assert.Equal(2, result.Count());

        Assert.All(result, item => Assert.Equal(1, item.CategoryId));
    }

    // Ürünler artan fiyat sırasına göre listelenebilir.
    [Fact]
    public void MenuService_SortsByPrice()
    {
        SeedMenu();

        var result = _menu.SortByPrice(true);

        Assert.Equal(new[] { 2m, 5m, 10m }, result.Select(item => item.Price));
    }

    // Ürün güncelleme işlemini test eder.
    [Fact]
    public void MenuService_UpdatesProduct()
    {
        SeedMenu();

        var product = _menu.GetById(1)!;

        product.UpdatePrice(12m);

        _menu.Update(product);

        Assert.Equal(12m, _menu.GetById(1)!.Price);
    }

    // Sipariş geçmişindeki ürün silinemez.
    [Fact]
    public void MenuService_RejectsReferencedProduct()
    {
        SeedMenu();

        _orders.Create(1, 3);
        _orders.AddItem(1, 1, 2);

        Assert.Throws<InvalidOperationException>(() => _menu.Delete(1));

        Assert.NotNull(_menu.GetById(1));
    }

    // Satışa kapalı ürün siparişe eklenemez.
    [Fact]
    public void OrderService_RejectsUnavailableProduct()
    {
        SeedMenu();

        _menu.SetAvailability(1, false);

        _orders.Create(1, 3);

        Assert.Throws<InvalidOperationException>(() => _orders.AddItem(1, 1, 2));

        Assert.Empty(_orders.GetById(1)!.Items);
    }

    // Sipariş oluşturma ve toplam hesaplama işlemi.
    [Fact]
    public void OrderService_CalculatesOrderTotal()
    {
        SeedMenu();

        _orders.Create(1, 3);

        _orders.AddItem(1, 1, 2);
        _orders.AddItem(1, 2, 2);

        var order = _orders.GetById(1)!;

        Assert.Equal(24m, order.Subtotal);
        Assert.Equal(24m, order.Total);
    }

    // Kategori bazlı indirim işlemini test eder.
    [Fact]
    public void OrderService_AppliesCategoryDiscount()
    {
        SeedMenu();

        _orders.Create(1, 3);

        _orders.AddItem(1, 1, 2);
        _orders.AddItem(1, 2, 2);

        _orders.ApplyDiscount(1, new CategoryDiscount(1, 20m));

        var order = _orders.GetById(1)!;

        Assert.Equal(24m, order.Subtotal);
        Assert.Equal(4m, order.DiscountAmount);
        Assert.Equal(20m, order.Total);
    }

    // Sipariş durumuna göre filtreleme yapılabilir.
    [Fact]
    public void OrderService_FiltersByStatus()
    {
        SeedMenu();

        _orders.Create(1, 3);
        _orders.Create(2, 5);

        _orders.Cancel(2);

        var pending = _orders.FilterByStatus(OrderStatus.Pending);

        var cancelled = _orders.FilterByStatus(OrderStatus.Cancelled);

        Assert.Single(pending);
        Assert.Single(cancelled);
    }

    // Boş sistemde rapor değerleri sıfır olmalıdır.
    [Fact]
    public void ReportService_HandlesEmptyData()
    {
        var report = _reports.GetSalesReport();

        Assert.Equal(0, report.TotalOrders);
        Assert.Equal(0m, report.NetRevenue);
        Assert.Equal(0m, report.AverageOrderValue);
    }

    // Sadece tamamlanan siparişler gelire dahil edilir.
    [Fact]
    public void ReportService_ExcludesUncompletedOrders()
    {
        SeedMenu();

        // Tamamlanan sipariş.
        _orders.Create(1, 3);
        _orders.AddItem(1, 1, 2);
        _orders.StartPreparing(1);
        _orders.Complete(1);

        // Bekleyen sipariş.
        _orders.Create(2, 4);
        _orders.AddItem(2, 1, 3);

        // İptal edilen sipariş.
        _orders.Create(3, 5);
        _orders.AddItem(3, 1, 4);
        _orders.Cancel(3);

        var report = _reports.GetSalesReport();

        Assert.Equal(3, report.TotalOrders);
        Assert.Equal(1, report.CompletedOrders);
        Assert.Equal(1, report.PendingOrders);
        Assert.Equal(1, report.CancelledOrders);
        Assert.Equal(20m, report.NetRevenue);
    }

    // En çok satılan ürünleri test eder.
    [Fact]
    public void ReportService_ReturnsTopProducts()
    {
        SeedMenu();

        _orders.Create(1, 3);

        _orders.AddItem(1, 1, 2);
        _orders.AddItem(1, 2, 5);

        _orders.StartPreparing(1);
        _orders.Complete(1);

        var products = _reports.GetTopProducts();

        var first = products.First();

        Assert.Equal(2, first.ProductId);
        Assert.Equal(5, first.QuantitySold);
        Assert.Equal(10m, first.GrossRevenue);
    }

    // Kategori bazlı satış raporunu test eder.
    [Fact]
    public void ReportService_ReturnsCategorySales()
    {
        SeedMenu();

        _orders.Create(1, 3);

        _orders.AddItem(1, 1, 2);
        _orders.AddItem(1, 2, 3);

        _orders.StartPreparing(1);
        _orders.Complete(1);

        var result = _reports.GetCategorySales();

        var food = result.Single(item => item.CategoryId == 1);

        Assert.Equal(2, food.QuantitySold);
        Assert.Equal(20m, food.GrossRevenue);
    }

    // Sistemin baştan sona iş akışını test eder.
    [Fact]
    public void RestaurantWorkflow_CompletesSuccessfully()
    {
        SeedMenu();

        _orders.Create(1, 7);

        _orders.AddItem(1, 1, 2);
        _orders.AddItem(1, 2, 2);

        _orders.ApplyDiscount(1, new PercentageDiscount(10m));

        _orders.StartPreparing(1);
        _orders.Complete(1);

        var order = _orders.GetById(1)!;
        var report = _reports.GetSalesReport();

        Assert.Equal(OrderStatus.Completed, order.Status);

        Assert.Equal(24m, report.GrossRevenue);
        Assert.Equal(2.4m, report.TotalDiscounts);
        Assert.Equal(21.6m, report.NetRevenue);

        // Bütün ilişkilerin geçerli olduğunu doğrular.
        _integrity.Validate();
    }

    // Test dosyalarını temizler.
    public void Dispose()
    {
        if (Directory.Exists(_dataDirectory))
        {
            Directory.Delete(_dataDirectory, recursive: true);
        }
    }
}
