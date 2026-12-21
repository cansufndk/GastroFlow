namespace GastroFlow.Domain.Models;

// MenuItem sınıfından türetilen içecek sınıfıdır.
public class Drink : MenuItem
{
    // İçeceğin mililitre cinsinden hacmini tutar.
    public int VolumeMl { get; private set; }

    // İçecek nesnesini oluşturur.
    public Drink(int id, string name, decimal price, int categoryId, int volumeMl)
        : base(id, name, price, categoryId)
    {
        // Hacim bilgisini doğrulayarak kaydeder.
        UpdateVolume(volumeMl);
    }

    // İçeceğin hacmini kontrollü şekilde günceller.
    public void UpdateVolume(int volumeMl)
    {
        // Sıfır veya negatif hacim girilmesini engeller.
        if (volumeMl <= 0)
            throw new ArgumentException("Volume must be positive.");

        VolumeMl = volumeMl;
    }

    // Polymorphism:
    // İçeceğe özel açıklama oluşturur.
    public override string GetDescription()
    {
        return $"{Name} - Drink ({VolumeMl} ml)";
    }
}
