// Arda Çağdaş Elmalı — Oda Modülü

using HotelReservation.Interfaces;
using HotelReservation.Models;

namespace HotelReservation.Repositories;

// Şimdilik özel sorgusu yok; ortak CRUD Repository<T>'den gelir. Özelliğe ait bir sorgu gerekirse buraya yazılır,
// diğer repository'ler şişmez (ISP — 11_Interface)
public class AmenityRepository : Repository<Amenity>, IAmenityRepository
{
}
