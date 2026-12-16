// Arda Çağdaş Elmalı — Ortak Çekirdek

namespace HotelReservation.Models;

// Tüm tabloların ortak alanlarını taşıyan soyut temel sınıf
public abstract class BaseEntity
{
    // protected: sadece alt sınıflar çağırabilir (9_Sınıf_Türleri — abstract sınıfta protected constructor)
    protected BaseEntity()
    {
        CreatedDate = DateTime.Now; // Kayıt oluşturulma zamanı
    }

    public int Id { get; set; }                  // PK — tüm tablolarda ortak
    public DateTime CreatedDate { get; set; }
}
