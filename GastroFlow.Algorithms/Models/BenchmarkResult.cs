namespace GastroFlow.Algorithms.Models;

// Performans ölçümlerinin sonuçlarını saklar.
public class BenchmarkResult
{
    public string Structure { get; init; } = string.Empty;

    public int DatasetSize { get; init; }

    public int SearchOperations { get; init; }

    public int Repetitions { get; init; }

    // Ortalama ekleme süresi (milisaniye).
    public double InsertMilliseconds { get; init; }

    // Ortalama toplam arama süresi (milisaniye).
    public double SearchMilliseconds { get; init; }

    // Başarılı arama sayısı.
    public int FoundRecords { get; init; }
}
