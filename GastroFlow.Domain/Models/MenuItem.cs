namespace GastroFlow.Domain.Models;

// Abstraction (Soyutlama):
// Tüm menü ürünlerinin ortak özelliklerini içeren soyut sınıftır.
// Bu sınıftan doğrudan nesne oluşturulamaz.
public abstract class MenuItem
{
    // Ürünün benzersiz kimlik numarası.
    public int Id { get; }

    // Encapsulation (Kapsülleme):
    // Private set sayesinde özellikler dışarıdan doğrudan değiştirilemez.
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int CategoryId { get; private set; }
    public bool IsAvailable { get; private set; }

    // Constructor: Nesne oluşturulurken çalışır.
    // Protected olduğu için alt sınıflar tarafından kullanılabilir.
    protected MenuItem(int id, string name, decimal price, int categoryId)
    {
        // Geçersiz ID ile ürün oluşturulmasını engeller.
        if (id <= 0)
            throw new ArgumentException("ID must be positive.");

        if (categoryId <= 0)
            throw new ArgumentException("Invalid category ID.");

        Id = id;
        CategoryId = categoryId;

        // İsim ve fiyat doğrulama metotlarını çağırır.
        UpdateName(name);
        UpdatePrice(price);

        // Yeni ürün varsayılan olarak satışa açıktır.
        IsAvailable = true;
    }

    // Ürünün adını kontrollü şekilde günceller.
    public void UpdateName(string name)
    {
        // Boş veya sadece boşluk içeren isimleri engeller.
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");

        Name = name.Trim();
    }

    // Ürün fiyatını günceller.
    public void UpdatePrice(decimal price)
    {
        // Negatif veya sıfır fiyat girilmesini engeller.
        if (price <= 0)
            throw new ArgumentException("Price must be positive.");

        Price = price;
    }

    // Ürünün kategori numarasını günceller.
    public void UpdateCategory(int categoryId)
    {
        if (categoryId <= 0)
            throw new ArgumentException("Invalid category ID.");

        CategoryId = categoryId;
    }

    // Ürünün satışa açık veya kapalı olmasını sağlar.
    public void SetAvailability(bool isAvailable)
    {
        IsAvailable = isAvailable;
    }

    // Polymorphism (Çok biçimlilik):
    // Her alt sınıf bu metodu kendisine uygun şekilde uygulamalıdır.
    public abstract string GetDescription();
}
