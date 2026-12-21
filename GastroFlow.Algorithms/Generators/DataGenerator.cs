using GastroFlow.Algorithms.Models;

namespace GastroFlow.Algorithms.Generators;

// Performans testleri için yapay restoran verileri üretir.
public static class DataGenerator
{
    public static IReadOnlyList<MenuRecord> Generate(int count, int seed = 42, bool shuffle = true)
    {
        if (count <= 0)
            throw new ArgumentException("Count must be positive.");

        // Sabit seed sayesinde aynı test verileri üretilebilir.
        var random = new Random(seed);

        var records = new List<MenuRecord>(count);

        string[] names =
        {
            "Burger",
            "Pizza",
            "Pasta",
            "Coffee",
            "Cola",
            "Salad",
            "Cake",
            "Sandwich",
            "Soup",
        };

        for (int i = 1; i <= count; i++)
        {
            string name = $"{names[random.Next(names.Length)]} {i}";

            // 1 ile 50 Euro arasında fiyat üretir.
            decimal price = random.Next(100, 5001) / 100m;

            records.Add(new MenuRecord(i, name, price));
        }

        // Fisher-Yates algoritması ile kayıtları karıştırır.
        if (shuffle)
        {
            for (int i = records.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);

                (records[i], records[j]) = (records[j], records[i]);
            }
        }

        return records.AsReadOnly();
    }

    // Arama testlerinde kullanılacak ID değerlerini üretir.
    public static int[] GenerateSearchIds(int datasetSize, int searchCount, int seed = 42)
    {
        if (datasetSize <= 0 || searchCount <= 0)
            throw new ArgumentException("Invalid size.");

        var random = new Random(seed);

        var ids = new int[searchCount];

        for (int i = 0; i < searchCount; i++)
        {
            // Hem mevcut hem bulunmayan ID'ler üretilir.
            ids[i] = random.Next(1, datasetSize * 2 + 1);
        }

        return ids;
    }
}
