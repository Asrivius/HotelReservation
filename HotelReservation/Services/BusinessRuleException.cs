// Taha Andız — Ortak Çekirdek

namespace HotelReservation.Services;

// İş kuralı ihlali; mesajı doğrudan kullanıcıya gösterilir. sealed → kalıtım burada biter (9_Sınıf_Türleri)
public sealed class BusinessRuleException : Exception   // Kalıtım: .NET'in Exception sınıfından türer (4_Kalıtım)
{
    // Mesajı temel sınıfa iletir
    public BusinessRuleException(string message) : base(message)
    {
    }
}
