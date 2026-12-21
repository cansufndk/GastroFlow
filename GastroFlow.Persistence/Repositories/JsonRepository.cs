using System.Text.Json;
using GastroFlow.Domain.Interfaces;

namespace GastroFlow.Persistence.Repositories;

// Generic Repository:
// Farklı veri türlerinin JSON dosyalarında saklanmasını sağlar.
public class JsonRepository<T> : IRepository<T>
    where T : class
{
    private readonly string _filePath;

    // Nesnenin ID değerini almak için kullanılan fonksiyon.
    private readonly Func<T, int> _getId;

    // JSON dosyasının okunabilir şekilde yazılmasını sağlar.
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    public JsonRepository(string dataDirectory, string fileName, Func<T, int> getId)
    {
        // Veri klasörü yoksa oluşturulur.
        Directory.CreateDirectory(dataDirectory);

        _filePath = Path.Combine(dataDirectory, fileName);
        _getId = getId;
    }

    // JSON dosyasındaki tüm kayıtları okur.
    private List<T> Load()
    {
        // İlk çalıştırmada dosya yoksa boş liste döndürür.
        if (!File.Exists(_filePath))
            return new List<T>();

        try
        {
            string json = File.ReadAllText(_filePath);

            var items = JsonSerializer.Deserialize<List<T>>(json, _options);

            if (items is null)
                throw new InvalidDataException("Invalid JSON data.");

            // Aynı ID'ye sahip kayıtların bulunmasını engeller.
            if (items.GroupBy(_getId).Any(g => g.Count() > 1))
                throw new InvalidDataException("Duplicate IDs detected.");

            return items;
        }
        catch (JsonException ex)
        {
            // Bozuk dosya boş liste olarak kabul edilmez.
            // Böylece mevcut verilerin üzerine yazılmaz.
            throw new InvalidDataException("JSON file is corrupted.", ex);
        }
    }

    // Verileri güvenli şekilde JSON dosyasına kaydeder.
    private void Save(List<T> items)
    {
        string tempPath = _filePath + ".tmp";
        string backupPath = _filePath + ".bak";

        try
        {
            string json = JsonSerializer.Serialize(items, _options);

            // Önce geçici dosyaya yazılır.
            File.WriteAllText(tempPath, json);

            // Mevcut dosyanın yedeği alınır.
            if (File.Exists(_filePath))
            {
                File.Copy(_filePath, backupPath, true);
            }

            // Geçici dosya asıl dosyanın yerine geçirilir.
            File.Move(tempPath, _filePath, true);
        }
        finally
        {
            // İşlem sonunda geçici dosya temizlenir.
            if (File.Exists(tempPath))
                File.Delete(tempPath);
        }
    }

    // Tüm kayıtları getirir.
    public IReadOnlyList<T> GetAll()
    {
        return Load().AsReadOnly();
    }

    // ID üzerinden kayıt arar.
    public T? GetById(int id)
    {
        return Load().FirstOrDefault(item => _getId(item) == id);
    }

    // Yeni kayıt ekler.
    public void Add(T entity)
    {
        var items = Load();

        // Benzersiz ID kontrolü yapılır.
        if (items.Any(item => _getId(item) == _getId(entity)))
        {
            throw new InvalidOperationException("An item with this ID already exists.");
        }

        items.Add(entity);
        Save(items);
    }

    // Mevcut kaydı günceller.
    public void Update(T entity)
    {
        var items = Load();

        int index = items.FindIndex(item => _getId(item) == _getId(entity));

        if (index == -1)
            throw new KeyNotFoundException("Item not found.");

        items[index] = entity;
        Save(items);
    }

    // ID üzerinden kayıt siler.
    public void Delete(int id)
    {
        var items = Load();

        int removed = items.RemoveAll(item => _getId(item) == id);

        if (removed == 0)
            throw new KeyNotFoundException("Item not found.");

        Save(items);
    }
}
