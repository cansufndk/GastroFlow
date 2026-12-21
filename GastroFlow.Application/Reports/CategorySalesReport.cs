namespace GastroFlow.Application.Reports;

// Kategori bazında satış istatistiklerini temsil eder.
public class CategorySalesReport
{
    public int CategoryId { get; init; }

    public string CategoryName { get; init; } = string.Empty;

    public int QuantitySold { get; init; }

    public decimal GrossRevenue { get; init; }
}
