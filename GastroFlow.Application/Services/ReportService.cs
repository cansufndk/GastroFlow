using GastroFlow.Application.Reports;
using GastroFlow.Domain.Enums;
using GastroFlow.Domain.Interfaces;
using GastroFlow.Domain.Models;

namespace GastroFlow.Application.Services;

// Restoranın satış raporlarını oluşturur.
public class ReportService
{
    private readonly IRepository<Order> _orders;
    private readonly IRepository<Category> _categories;

    public ReportService(IRepository<Order> orders, IRepository<Category> categories)
    {
        _orders = orders;
        _categories = categories;
    }

    // Genel satış raporunu oluşturur.
    public SalesReport GetSalesReport()
    {
        var orders = _orders.GetAll();

        // Sadece tamamlanan siparişler gelir olarak hesaplanır.
        var completed = orders.Where(order => order.Status == OrderStatus.Completed).ToList();

        decimal revenue = completed.Sum(order => order.Total);

        return new SalesReport
        {
            TotalOrders = orders.Count,

            CompletedOrders = completed.Count,

            PendingOrders = orders.Count(order => order.Status == OrderStatus.Pending),

            PreparingOrders = orders.Count(order => order.Status == OrderStatus.Preparing),

            CancelledOrders = orders.Count(order => order.Status == OrderStatus.Cancelled),

            GrossRevenue = completed.Sum(order => order.Subtotal),

            TotalDiscounts = completed.Sum(order => order.DiscountAmount),

            NetRevenue = revenue,

            // Sıfıra bölme hatasını engeller.
            AverageOrderValue = completed.Count == 0 ? 0m : revenue / completed.Count,
        };
    }

    // En çok satılan ürünleri listeler.
    public IReadOnlyList<ProductSalesReport> GetTopProducts()
    {
        return GetCompletedOrders()
            // Siparişlerin içerisindeki ürünleri tek listeye çevirir.
            .SelectMany(order => order.Items)
            // Ürünleri benzersiz ID değerine göre gruplar.
            .GroupBy(item => item.MenuItemId)
            .Select(group => new ProductSalesReport
            {
                ProductId = group.Key,

                ProductName = group.First().Name,

                QuantitySold = group.Sum(item => item.Quantity),

                GrossRevenue = group.Sum(item => item.TotalPrice),
            })
            // En çok satılan ürünü ilk sıraya getirir.
            .OrderByDescending(item => item.QuantitySold)
            .ToList()
            .AsReadOnly();
    }

    // Kategorilere göre satış raporu oluşturur.
    public IReadOnlyList<CategorySalesReport> GetCategorySales()
    {
        // Kategori isimlerine hızlı erişmek için Dictionary kullanır.
        var categories = _categories.GetAll().ToDictionary(category => category.Id);

        return GetCompletedOrders()
            .SelectMany(order => order.Items)
            .GroupBy(item => item.CategoryId)
            .Select(group => new CategorySalesReport
            {
                CategoryId = group.Key,

                CategoryName = categories.TryGetValue(group.Key, out var category)
                    ? category.Name
                    : "Unknown Category",

                QuantitySold = group.Sum(item => item.Quantity),

                GrossRevenue = group.Sum(item => item.TotalPrice),
            })
            .OrderByDescending(item => item.GrossRevenue)
            .ToList()
            .AsReadOnly();
    }

    // Sadece tamamlanmış siparişleri getirir.
    private IEnumerable<Order> GetCompletedOrders()
    {
        return _orders.GetAll().Where(order => order.Status == OrderStatus.Completed);
    }
}
