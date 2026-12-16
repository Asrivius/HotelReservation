// Arda Çağdaş Elmalı — Oda Modülü

using HotelReservation.Models;

namespace HotelReservation.Interfaces;

// Özellik tablosunun sözleşmesi; ortak CRUD IRepository<Amenity>'den gelir (arayüz kalıtımı — 11_Interface).
// Şimdilik boş: özelliğe ait bir sorgu gerekirse buraya eklenir, diğer arayüzler şişmez (ISP)
public interface IAmenityRepository : IRepository<Amenity>
{
}
