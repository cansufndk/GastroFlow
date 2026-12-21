namespace GastroFlow.Domain.Models;

// Menü ürünlerinin kategorilerini temsil eder.
// Örneğin: Main Courses, Drinks, Desserts.
public class Category
{
    // Kategorinin benzersiz kimlik numarası.
    public int Id { get; }

    // Kategori adı dışarıdan doğrudan değiştirilemez.
    public string Name { get; private set; } = string.Empty;

    // Constructor: Yeni kategori oluşturur.
    public Category(int id, string name)
    {
        if (id <= 0)
            throw new ArgumentException("ID must be positive.");

        Id = id;
        UpdateName(name);
    }

    // Kategori adını doğrulayarak günceller.
    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name is required.");

        Name = name.Trim();
    }
}
