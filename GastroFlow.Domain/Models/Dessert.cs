namespace GastroFlow.Domain.Models;

// MenuItem sınıfından türetilen tatlı sınıfıdır.
public class Dessert : MenuItem
{
    // Tatlının şeker içerip içermediğini belirtir.
    public bool ContainsSugar { get; private set; }

    // Tatlı nesnesini oluşturur.
    public Dessert(int id, string name, decimal price, int categoryId, bool containsSugar)
        : base(id, name, price, categoryId)
    {
        ContainsSugar = containsSugar;
    }

    // Tatlının şeker bilgisini günceller.
    public void SetSugarContent(bool containsSugar)
    {
        ContainsSugar = containsSugar;
    }

    // Polymorphism:
    // Tatlının şeker durumuna göre açıklama döndürür.
    public override string GetDescription()
    {
        return ContainsSugar ? $"{Name} - Dessert with sugar" : $"{Name} - Sugar-free dessert";
    }
}
