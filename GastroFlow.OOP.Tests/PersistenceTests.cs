using GastroFlow.Application.Patterns;
using GastroFlow.Application.Services;
using GastroFlow.Domain.Enums;
using GastroFlow.Domain.Interfaces;
using GastroFlow.Domain.Models;
using GastroFlow.Persistence.DTOs;
using GastroFlow.Persistence.Repositories;
using Xunit;

namespace GastroFlow.OOP.Tests;

public class PersistenceTests : IDisposable
{
    private readonly string _dataDirectory;

    // Her test için bağımsız geçici klasör oluşturur.
    public PersistenceTests()
    {
        _dataDirectory = Path.Combine(
            Path.GetTempPath(),
            "GastroFlowTests",
            Guid.NewGuid().ToString()
        );

        Directory.CreateDirectory(_dataDirectory);
    }

    // Kategori repository nesnesini oluşturur.
    private IRepository<Category> CreateCategoryRepository()
    {
        return new MappedRepository<Category, CategoryDto>(
            new JsonRepository<CategoryDto>(_dataDirectory, "categories.json", dto => dto.Id),
            CategoryDto.FromDomain,
            dto => dto.ToDomain()
        );
    }

    // Menü repository nesnesini oluşturur.
    private IRepository<MenuItem> CreateMenuRepository()
    {
        return new MappedRepository<MenuItem, MenuItemDto>(
            new JsonRepository<MenuItemDto>(_dataDirectory, "menu.json", dto => dto.Id),
            MenuItemDto.FromDomain,
            dto => dto.ToDomain()
        );
    }

    // Sipariş repository nesnesini oluşturur.
    private IRepository<Order> CreateOrderRepository()
    {
        return new MappedRepository<Order, OrderDto>(
            new JsonRepository<OrderDto>(_dataDirectory, "orders.json", dto => dto.Id),
            OrderDto.FromDomain,
            dto => dto.ToDomain()
        );
    }

    // Dosya yoksa boş koleksiyon dönmelidir.
    [Fact]
    public void MissingFile_ReturnsEmptyCollection()
    {
        var repository = CreateCategoryRepository();

        Assert.Empty(repository.GetAll());
    }

    // Kayıt yeniden yüklenebilmeli ve ID korunmalıdır.
    [Fact]
    public void Category_RoundTrip_PreservesData()
    {
        var repository = CreateCategoryRepository();

        repository.Add(new Category(1, "Food"));

        // Yeni repository uygulamanın yeniden açılmasını simüle eder.
        var reopened = CreateCategoryRepository();

        var category = reopened.GetById(1);

        Assert.NotNull(category);
        Assert.Equal(1, category.Id);
        Assert.Equal("Food", category.Name);
    }

    // Alt sınıfların JSON içinde korunmasını test eder.
    [Fact]
    public void MenuItems_RoundTrip_PreservesConcreteTypes()
    {
        var repository = CreateMenuRepository();

        repository.Add(new Food(1, "Salad", 5m, 1, true));

        repository.Add(new Drink(2, "Cola", 2m, 2, 330));

        repository.Add(new Dessert(3, "Cake", 4m, 3, true));

        var reopened = CreateMenuRepository();

        var food = Assert.IsType<Food>(reopened.GetById(1));

        var drink = Assert.IsType<Drink>(reopened.GetById(2));

        var dessert = Assert.IsType<Dessert>(reopened.GetById(3));

        Assert.True(food.IsVegetarian);
        Assert.Equal(330, drink.VolumeMl);
        Assert.True(dessert.ContainsSugar);
    }

    // Sipariş ilişkileri ve indirim bilgileri korunmalıdır.
    [Fact]
    public void Order_RoundTrip_PreservesRelationships()
    {
        var repository = CreateOrderRepository();

        var order = new Order(1, 5);

        order.AddItem(new Food(10, "Pizza", 10m, 1, false), 2);

        var pricing = new OrderPricingService();

        pricing.ApplyDiscount(order, new PercentageDiscount(10m));

        order.StartPreparing();
        order.Complete();

        repository.Add(order);

        var reopened = CreateOrderRepository();

        var restored = reopened.GetById(1);

        Assert.NotNull(restored);
        Assert.Equal(5, restored.TableNumber);
        Assert.Equal(OrderStatus.Completed, restored.Status);
        Assert.Equal(order.CreatedAt, restored.CreatedAt);
        Assert.Equal(20m, restored.Subtotal);
        Assert.Equal(2m, restored.DiscountAmount);
        Assert.Equal(18m, restored.Total);

        var item = Assert.Single(restored.Items);

        Assert.Equal(10, item.MenuItemId);
        Assert.Equal(1, item.CategoryId);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(10m, item.UnitPrice);
    }

    // Güncelleme işleminin kalıcı olduğunu test eder.
    [Fact]
    public void Update_PersistsChanges()
    {
        var repository = CreateCategoryRepository();

        repository.Add(new Category(1, "Food"));

        var category = repository.GetById(1)!;

        category.UpdateName("Main Courses");

        repository.Update(category);

        var reopened = CreateCategoryRepository();

        Assert.Equal("Main Courses", reopened.GetById(1)?.Name);
    }

    // Silinen kayıt yeniden yüklenmemelidir.
    [Fact]
    public void Delete_RemovesStoredRecord()
    {
        var repository = CreateCategoryRepository();

        repository.Add(new Category(1, "Food"));

        repository.Delete(1);

        var reopened = CreateCategoryRepository();

        Assert.Empty(reopened.GetAll());
    }

    // Aynı ID ile ikinci kayıt oluşturulamaz.
    [Fact]
    public void Add_RejectsDuplicateId()
    {
        var repository = CreateCategoryRepository();

        repository.Add(new Category(1, "Food"));

        Assert.Throws<InvalidOperationException>(() => repository.Add(new Category(1, "Drinks")));

        Assert.Single(repository.GetAll());
    }

    // Bozuk JSON dosyası sessizce değiştirilmemelidir.
    [Fact]
    public void CorruptedJson_RejectsReadAndWrite()
    {
        string path = Path.Combine(_dataDirectory, "categories.json");

        const string corrupted = "{ invalid json";

        File.WriteAllText(path, corrupted);

        var repository = CreateCategoryRepository();

        Assert.Throws<InvalidDataException>(() => repository.GetAll());

        Assert.Throws<InvalidDataException>(() => repository.Add(new Category(1, "Food")));

        // Orijinal bozuk dosyanın üzerine yazılmadığını doğrular.
        Assert.Equal(corrupted, File.ReadAllText(path));
    }

    // JSON içindeki tekrarlanan ID değerlerini tespit eder.
    [Fact]
    public void StoredDuplicateIds_AreRejected()
    {
        string path = Path.Combine(_dataDirectory, "categories.json");

        File.WriteAllText(
            path,
            """
            [
                {"Id": 1, "Name": "Food"},
                {"Id": 1, "Name": "Drinks"}
            ]
            """
        );

        var repository = CreateCategoryRepository();

        Assert.Throws<InvalidDataException>(() => repository.GetAll());
    }

    // Domain kurallarına aykırı saklanan verileri tespit eder.
    [Fact]
    public void InvalidDomainData_IsRejected()
    {
        string path = Path.Combine(_dataDirectory, "categories.json");

        File.WriteAllText(
            path,
            """
            [
                {"Id": 1, "Name": ""}
            ]
            """
        );

        var repository = CreateCategoryRepository();

        Assert.Throws<InvalidDataException>(() => repository.GetAll());
    }

    // Güncelleme sırasında eski dosyanın yedeği alınmalıdır.
    [Fact]
    public void Update_CreatesBackup()
    {
        var repository = CreateCategoryRepository();

        repository.Add(new Category(1, "Food"));

        string path = Path.Combine(_dataDirectory, "categories.json");

        string original = File.ReadAllText(path);

        repository.Update(new Category(1, "Main Courses"));

        string backupPath = path + ".bak";

        Assert.True(File.Exists(backupPath));

        Assert.Equal(original, File.ReadAllText(backupPath));
    }

    // Başarılı kayıt sonrasında geçici dosya kalmamalıdır.
    [Fact]
    public void Save_RemovesTemporaryFile()
    {
        var repository = CreateCategoryRepository();

        repository.Add(new Category(1, "Food"));

        string path = Path.Combine(_dataDirectory, "categories.json.tmp");

        Assert.False(File.Exists(path));
    }

    // Geçerli ilişkiler veri bütünlüğü kontrolünden geçmelidir.
    [Fact]
    public void Integrity_ValidRelationships_AreAccepted()
    {
        var categories = CreateCategoryRepository();
        var menu = CreateMenuRepository();
        var orders = CreateOrderRepository();

        categories.Add(new Category(1, "Food"));

        var food = new Food(1, "Pizza", 10m, 1, false);

        menu.Add(food);

        var order = new Order(1, 3);
        order.AddItem(food, 2);

        orders.Add(order);

        var integrity = new DataIntegrityService(categories, menu, orders);

        integrity.Validate();
    }

    // Var olmayan kategoriye bağlı ürün kabul edilmemelidir.
    [Fact]
    public void Integrity_MissingCategory_IsRejected()
    {
        var categories = CreateCategoryRepository();
        var menu = CreateMenuRepository();
        var orders = CreateOrderRepository();

        menu.Add(new Food(1, "Pizza", 10m, 99, false));

        var integrity = new DataIntegrityService(categories, menu, orders);

        Assert.Throws<InvalidDataException>(() => integrity.Validate());
    }

    // Var olmayan ürüne bağlı sipariş tespit edilmelidir.
    [Fact]
    public void Integrity_MissingMenuItem_IsRejected()
    {
        var categories = CreateCategoryRepository();
        var menu = CreateMenuRepository();
        var orders = CreateOrderRepository();

        categories.Add(new Category(1, "Food"));

        var order = new Order(1, 3);

        order.AddItem(new Food(99, "Pizza", 10m, 1, false), 1);

        orders.Add(order);

        var integrity = new DataIntegrityService(categories, menu, orders);

        Assert.Throws<InvalidDataException>(() => integrity.Validate());
    }

    // Veriye erişilemeyen depolama konumunu test eder.
    [Fact]
    public void UnavailableStorageLocation_IsRejected()
    {
        string blockedPath = Path.Combine(_dataDirectory, "blocked-storage");

        File.WriteAllText(blockedPath, "Existing file");

        Assert.ThrowsAny<IOException>(() =>
        {
            new JsonRepository<CategoryDto>(blockedPath, "categories.json", dto => dto.Id);
        });

        Assert.Equal("Existing file", File.ReadAllText(blockedPath));
    }

    // Kaydetme başarısız olduğunda mevcut veriyi korur.
    [Fact]
    public void FailedSave_PreservesExistingData()
    {
        var repository = CreateCategoryRepository();

        repository.Add(new Category(1, "Food"));

        string filePath = Path.Combine(_dataDirectory, "categories.json");

        string originalJson = File.ReadAllText(filePath);

        string temporaryPath = filePath + ".tmp";

        // Geçici dosyanın oluşturulmasını engeller.
        Directory.CreateDirectory(temporaryPath);

        var exception = Record.Exception(() => repository.Add(new Category(2, "Drinks")));

        Assert.NotNull(exception);

        Assert.True(exception is IOException or UnauthorizedAccessException);

        Assert.Equal(originalJson, File.ReadAllText(filePath));

        var reopened = CreateCategoryRepository();

        Assert.Single(reopened.GetAll());
        Assert.NotNull(reopened.GetById(1));
        Assert.Null(reopened.GetById(2));
    }

    // Test tamamlandığında geçici dosyaları temizler.
    public void Dispose()
    {
        if (Directory.Exists(_dataDirectory))
        {
            Directory.Delete(_dataDirectory, recursive: true);
        }
    }
}
