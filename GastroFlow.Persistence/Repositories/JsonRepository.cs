using System.Text.Json;
using GastroFlow.Domain.Interfaces;

namespace GastroFlow.Persistence.Repositories;

// JSON tabanlı generic repository implementasyonu.
public class JsonRepository<T> : IRepository<T>
    where T : class
{
    private readonly string _filePath;
    private readonly Func<T, int> _getId;

    // Aynı repository nesnesindeki eşzamanlı işlemleri kontrol eder.
    private readonly object _syncLock = new();

    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    public JsonRepository(string dataDirectory, string fileName, Func<T, int> getId)
    {
        Directory.CreateDirectory(dataDirectory);

        _filePath = Path.Combine(dataDirectory, fileName);
        _getId = getId;
    }

    // JSON dosyasından kayıtları yükler.
    private List<T> Load()
    {
        try
        {
            string json = File.ReadAllText(_filePath);

            var records = JsonSerializer.Deserialize<List<T>>(json, _options);

            if (records is null)
                throw new InvalidDataException("JSON data cannot be null.");

            ValidateRecords(records);

            return records;
        }
        catch (FileNotFoundException)
        {
            // İlk çalıştırmada dosya yoksa boş liste döndürür.
            return new List<T>();
        }
        catch (JsonException exception)
        {
            // Bozuk JSON dosyasını boş veri olarak kabul etmez.
            throw new InvalidDataException("JSON file is corrupted.", exception);
        }
        catch (UnauthorizedAccessException exception)
        {
            throw new IOException("Access to the data file is denied.", exception);
        }
    }

    // Kayıtların temel veri bütünlüğünü kontrol eder.
    private void ValidateRecords(List<T> records)
    {
        if (records.Any(record => record is null))
            throw new InvalidDataException("Null records are not allowed.");

        if (records.Any(record => _getId(record) <= 0))
            throw new InvalidDataException("Invalid record ID detected.");

        bool duplicateExists = records
            .GroupBy(record => _getId(record))
            .Any(group => group.Count() > 1);

        if (duplicateExists)
            throw new InvalidDataException("Duplicate IDs detected.");
    }

    // Kayıtları geçici dosya ve backup kullanarak saklar.
    private void Save(List<T> records)
    {
        ValidateRecords(records);

        string temporaryPath = _filePath + ".tmp";
        string backupPath = _filePath + ".bak";

        try
        {
            string json = JsonSerializer.Serialize(records, _options);

            // Önce geçici dosyaya yazılır.
            File.WriteAllText(temporaryPath, json);

            // Mevcut dosyanın yedeği alınır.
            if (File.Exists(_filePath))
            {
                File.Copy(_filePath, backupPath, overwrite: true);
            }

            // Geçici dosya asıl dosyanın yerine geçirilir.
            File.Move(temporaryPath, _filePath, overwrite: true);
        }
        finally
        {
            // İşlem tamamlandığında geçici dosya temizlenir.
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }

    // Tüm kayıtları getirir.
    public IReadOnlyList<T> GetAll()
    {
        lock (_syncLock)
        {
            return Load().AsReadOnly();
        }
    }

    // ID üzerinden kayıt arar.
    public T? GetById(int id)
    {
        lock (_syncLock)
        {
            return Load().FirstOrDefault(record => _getId(record) == id);
        }
    }

    // Yeni kayıt ekler.
    public void Add(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        lock (_syncLock)
        {
            var records = Load();

            if (records.Any(record => _getId(record) == _getId(entity)))
            {
                throw new InvalidOperationException("Record ID already exists.");
            }

            records.Add(entity);

            Save(records);
        }
    }

    // Mevcut kaydı günceller.
    public void Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        lock (_syncLock)
        {
            var records = Load();

            int index = records.FindIndex(record => _getId(record) == _getId(entity));

            if (index < 0)
                throw new KeyNotFoundException("Record not found.");

            records[index] = entity;

            Save(records);
        }
    }

    // ID üzerinden kayıt siler.
    public void Delete(int id)
    {
        lock (_syncLock)
        {
            var records = Load();

            int index = records.FindIndex(record => _getId(record) == id);

            if (index < 0)
                throw new KeyNotFoundException("Record not found.");

            records.RemoveAt(index);

            Save(records);
        }
    }
}
