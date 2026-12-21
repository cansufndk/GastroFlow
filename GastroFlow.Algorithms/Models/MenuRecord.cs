namespace GastroFlow.Algorithms.Models;

// Algoritma karşılaştırmalarında kullanılan menü kaydı.
// Immutable: Oluşturulduktan sonra özellikleri değiştirilemez.
public sealed class MenuRecord
{
    public int Id { get; }
    public string Name { get; }
    public decimal Price { get; }

    public MenuRecord(int id, string name, decimal price)
    {
        // Geçersiz kayıtların oluşturulmasını engeller.
        if (id <= 0)
            throw new ArgumentException("Invalid ID.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");

        if (price <= 0)
            throw new ArgumentException("Invalid price.");

        Id = id;
        Name = name.Trim();
        Price = price;
    }
}
