namespace GastroFlow.Domain.Models;

// Inheritance (Kalıtım):
// Food sınıfı MenuItem sınıfının özelliklerini ve metotlarını miras alır.
public class Food : MenuItem
{
    // Yemeğin vejetaryen olup olmadığını belirtir.
    public bool IsVegetarian { get; private set; }

    // Constructor: Yemek nesnesini oluşturur.
    public Food(int id, string name, decimal price, int categoryId, bool isVegetarian)
        // Ortak özellikleri üst sınıfın constructor metoduna gönderir.
        : base(id, name, price, categoryId)
    {
        IsVegetarian = isVegetarian;
    }

    // Vejetaryen durumunu günceller.
    public void SetVegetarian(bool value)
    {
        IsVegetarian = value;
    }

    // Override: Üst sınıftaki soyut metodu yeniden tanımlar.
    // Yemeğin türüne göre farklı açıklama döndürür.
    public override string GetDescription()
    {
        return IsVegetarian ? $"{Name} - Vegetarian Food" : $"{Name} - Food";
    }
}
