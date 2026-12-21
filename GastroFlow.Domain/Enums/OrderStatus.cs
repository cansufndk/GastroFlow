namespace GastroFlow.Domain.Enums;

// Enum: Siparişin alabileceği durumları sınırlandırır.
// Böylece geçersiz durum isimlerinin kullanılması engellenir.
public enum OrderStatus
{
    Pending, // Sipariş alındı.
    Preparing, // Sipariş hazırlanıyor.
    Completed, // Sipariş tamamlandı.
    Cancelled, // Sipariş iptal edildi.
}
