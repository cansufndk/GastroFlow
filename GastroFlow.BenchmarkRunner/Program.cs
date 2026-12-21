using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using GastroFlow.Algorithms.Benchmarks;

// Ölçümlerde kullanılacak veri büyüklükleri.
int[] datasetSizes = { 1000, 5000, 10000 };

const int searchCount = 1000;
const int repetitions = 5;

// Sonuçların kaydedileceği klasör.
string outputDirectory = Path.GetFullPath(args.Length > 0 ? args[0] : "Docs/Evidence/Algorithms");

Directory.CreateDirectory(outputDirectory);

Console.WriteLine("========================================");
Console.WriteLine("    GASTROFLOW PERFORMANCE BENCHMARK");
Console.WriteLine("========================================");

Console.WriteLine($"Runtime: {RuntimeInformation.FrameworkDescription}");
Console.WriteLine($"OS: {RuntimeInformation.OSDescription}");
Console.WriteLine($"Architecture: {RuntimeInformation.ProcessArchitecture}");
Console.WriteLine($"Logical processors: {Environment.ProcessorCount}");

Console.WriteLine();
Console.WriteLine($"Dataset sizes: {string.Join(", ", datasetSizes)}");
Console.WriteLine($"Search operations: {searchCount}");
Console.WriteLine($"Repetitions: {repetitions}");
Console.WriteLine("Random seed: 42");

Console.WriteLine();
Console.WriteLine("Running benchmarks...");

// Gerçek performans ölçümlerini çalıştırır.
var service = new BenchmarkService();

var results = service.Run(datasetSizes, searchCount, repetitions);

Console.WriteLine();
Console.WriteLine(new string('-', 76));

// Sonuç tablosunun başlıklarını oluşturur.
Console.WriteLine(
    $"{"Structure", -12}"
        + $"{"Records", 10}"
        + $"{"Insert (ms)", 16}"
        + $"{"Search (ms)", 16}"
        + $"{"Found", 10}"
);

Console.WriteLine(new string('-', 76));

// Ölçüm sonuçlarını terminalde formatlı olarak gösterir.
foreach (var result in results)
{
    Console.WriteLine(
        FormattableString.Invariant(
            $"{result.Structure, -12}{result.DatasetSize, 10}{result.InsertMilliseconds, 16:F6}{result.SearchMilliseconds, 16:F6}{result.FoundRecords, 10}"
        )
    );
}

Console.WriteLine(new string('-', 76));

// CSV dosyasının başlıklarını oluşturur.
var csv = new StringBuilder();

csv.AppendLine(
    "Structure,DatasetSize,SearchOperations,"
        + "Repetitions,InsertMilliseconds,"
        + "SearchMilliseconds,FoundRecords"
);

// Gerçek ölçüm sonuçlarını CSV formatına dönüştürür.
foreach (var result in results)
{
    csv.AppendLine(
        string.Join(
            ",",
            result.Structure,
            result.DatasetSize,
            result.SearchOperations,
            result.Repetitions,
            result.InsertMilliseconds.ToString("F6", CultureInfo.InvariantCulture),
            result.SearchMilliseconds.ToString("F6", CultureInfo.InvariantCulture),
            result.FoundRecords
        )
    );
}

// CSV dosyasını kaydeder.
string csvPath = Path.Combine(outputDirectory, "BenchmarkResults.csv");

File.WriteAllText(csvPath, csv.ToString());

// Ölçüm ortamına ait bilgileri kaydeder.
var environment = new StringBuilder();

environment.AppendLine("GastroFlow Benchmark Environment");
environment.AppendLine($"Date UTC: {DateTime.UtcNow:O}");
environment.AppendLine($"Runtime: {RuntimeInformation.FrameworkDescription}");
environment.AppendLine($"OS: {RuntimeInformation.OSDescription}");
environment.AppendLine($"Architecture: {RuntimeInformation.ProcessArchitecture}");
environment.AppendLine($"Logical processors: {Environment.ProcessorCount}");
environment.AppendLine($"Dataset sizes: {string.Join(", ", datasetSizes)}");
environment.AppendLine($"Search operations: {searchCount}");
environment.AppendLine($"Repetitions: {repetitions}");
environment.AppendLine("Random seed: 42");
environment.AppendLine("Timing method: Stopwatch");
environment.AppendLine("Result aggregation: Arithmetic mean");

#if DEBUG
environment.AppendLine("Build configuration: Debug");
#else
environment.AppendLine("Build configuration: Release");
#endif

string environmentPath = Path.Combine(outputDirectory, "BenchmarkEnvironment.txt");

File.WriteAllText(environmentPath, environment.ToString());

Console.WriteLine();
Console.WriteLine("Benchmark completed successfully.");
Console.WriteLine($"CSV saved: {csvPath}");
Console.WriteLine($"Environment saved: {environmentPath}");
