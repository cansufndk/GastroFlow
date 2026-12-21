using GastroFlow.Algorithms.Interfaces;
using GastroFlow.Algorithms.Models;

namespace GastroFlow.Algorithms.Linear;

// List tabanlı veri yapısı.
// Diğer veri yapıları için temel karşılaştırma noktasıdır.
public class ListStore : IRecordStore
{
    private readonly List<MenuRecord> _records = new();

    // Kayıt sayısını döndürür.
    // Time Complexity: O(1)
    public int Count => _records.Count;

    // Yeni kayıt ekler.
    // Benzersiz ID kontrolü nedeniyle O(n).
    public bool Insert(MenuRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        if (Search(record.Id) is not null)
            return false;

        _records.Add(record);

        return true;
    }

    // Linear Search (Doğrusal Arama).
    // Kayıtları sırayla kontrol eder.
    // Time Complexity: O(n)
    public MenuRecord? Search(int id)
    {
        foreach (var record in _records)
        {
            if (record.Id == id)
                return record;
        }

        return null;
    }

    // Mevcut kaydı günceller.
    // Time Complexity: O(n)
    public bool Update(MenuRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        for (int i = 0; i < _records.Count; i++)
        {
            if (_records[i].Id == record.Id)
            {
                _records[i] = record;
                return true;
            }
        }

        return false;
    }

    // ID üzerinden kayıt siler.
    // Arama ve eleman kaydırma nedeniyle O(n).
    public bool Delete(int id)
    {
        for (int i = 0; i < _records.Count; i++)
        {
            if (_records[i].Id == id)
            {
                _records.RemoveAt(i);
                return true;
            }
        }

        return false;
    }

    // Kayıtları ID değerine göre sıralar.
    // Şimdilik .NET LINQ sıralaması kullanılır.
    // Daha sonra kendi Merge Sort algoritmamızı yazacağız.
    public IReadOnlyList<MenuRecord> GetAllOrdered()
    {
        return _records.OrderBy(record => record.Id).ToList().AsReadOnly();
    }
}
