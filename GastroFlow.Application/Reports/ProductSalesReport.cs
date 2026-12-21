namespace GastroFlow.Application.Reports;

// Ürün bazında satış istatistiklerini temsil eder.
public class ProductSalesReport
{
    public int ProductId { get; init; }

    public string ProductName { get; init; } = string.Empty;

    public int QuantitySold { get; init; }

    // İndirim öncesi ürün satış tutarı.
    public decimal GrossRevenue { get; init; }
}
