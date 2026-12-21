namespace GastroFlow.Application.Reports;

// Restoranın genel satış istatistiklerini temsil eder.
public class SalesReport
{
    public int TotalOrders { get; init; }
    public int CompletedOrders { get; init; }
    public int PendingOrders { get; init; }
    public int PreparingOrders { get; init; }
    public int CancelledOrders { get; init; }

    // İndirim öncesi toplam satış tutarı.
    public decimal GrossRevenue { get; init; }

    // Uygulanan toplam indirim.
    public decimal TotalDiscounts { get; init; }

    // İndirim sonrası net satış geliri.
    public decimal NetRevenue { get; init; }

    // Ortalama sipariş tutarı.
    public decimal AverageOrderValue { get; init; }
}
