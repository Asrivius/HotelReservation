// Arda Çağdaş Elmalı — Oda Modülü

using HotelReservation.Data;
using HotelReservation.Helpers;
using HotelReservation.Interfaces;
using HotelReservation.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Repositories;

// Oda tablosu: ortak CRUD Repository<Room>'dan, özel sorgular ve N:M işlemleri kendi arayüzünden
public class RoomRepository : Repository<Room>, IRoomRepository
{
    private const string EmptyText = "-"; // Özelliği olmayan odada grid'de görünen metin

    // Tek oda, tipi ve özellikleriyle (düzenleme formu için)
    public Room? GetWithDetails(int id)
    {
        using var context = new AppDbContext();
        return context.Rooms
            .Include(room => room.RoomType)
            .Include(room => room.Amenities)
            .AsNoTracking()
            .FirstOrDefault(room => room.Id == id);
    }

    // Odalar grid'inin satırları. Select sadece gereken sütunları çeker: fotoğraf (Image) okunmaz, Include gerekmez (JOIN'i EF Core kurar).
    // Entity dönmediği için AsNoTracking de gerekmez. ToDisplayText SQL'e çevrilemez; EF Core son Select'teki böyle metotları
    // satırlar geldikten sonra bellekte çalıştırır (Where içinde olsaydı hata verirdi)
    public List<RoomListItem> Search(string text, RoomStatus status)
    {
        using var context = new AppDbContext();
        return FilterRooms(context, text, status)
            .OrderBy(room => room.RoomNumber.Length) // Metin sıralamasında "1000" < "201" olmasın diye önce uzunluk, sonra numara
            .ThenBy(room => room.RoomNumber)
            .Select(room => new RoomListItem
            {
                Id = room.Id,
                RoomNumber = room.RoomNumber,
                Floor = room.Floor,
                RoomTypeName = room.RoomType.Name,
                CategoryText = room.RoomType.Category.ToDisplayText(),
                StatusText = room.Status.ToDisplayText(),
                BasePrice = room.RoomType.BasePrice,
                AmenitiesText = room.Amenities.Any() ? string.Join(", ", room.Amenities.Select(amenity => amenity.Name)) : EmptyText, // Adlar virgülle yan yana
                MaxGuests = room.RoomType.MaxGuests
            })
            .ToList(); // Sorgu burada çalışır
    }

    // Filtre koşulları (11_CRUD Filtre → Where) sorguya adım adım eklenir;
    // IQueryable sadece sorguyu kurar, ToList çağrılana kadar veritabanına gitmez
    private static IQueryable<Room> FilterRooms(AppDbContext context, string text, RoomStatus status)
    {
        IQueryable<Room> query = context.Rooms;
        if (text.Length > 0)
        {
            query = query.Where(room => room.RoomNumber.Contains(text) || room.RoomType.Name.Contains(text));
        }
        if (status != RoomStatus.None)
        {
            query = query.Where(room => room.Status == status);
        }
        return query;
    }

    // Aynı numaralı başka oda var mı? Yeni odada excludeRoomId = 0 olduğu için hiçbir oda hariç tutulmaz
    public bool RoomNumberExists(string roomNumber, int excludeRoomId)
        => Exists(room => room.RoomNumber == roomNumber && room.Id != excludeRoomId);

    // Odanın herhangi bir rezervasyonu var mı? (iptal edilenler de geçmiş sayılır)
    public bool HasReservations(int roomId)
    {
        using var context = new AppDbContext();
        return context.Reservations.Any(reservation => reservation.RoomId == roomId);
    }

    // Odada durumu Konaklıyor olan rezervasyon var mı? Giriş yapan rezervasyonun kendisi hariç tutulur;
    // excludeReservationId = 0 ise hiçbir rezervasyon hariç tutulmaz
    public bool HasCheckedInReservation(int roomId, int excludeReservationId)
    {
        using var context = new AppDbContext();
        return context.Reservations.Any(reservation => reservation.RoomId == roomId
            && reservation.Id != excludeReservationId
            && reservation.Status == ReservationStatus.CheckedIn);
    }

    // Odanın aktif rezervasyonlarındaki en büyük kişi sayısı (RoomTypeRepository'deki metodun oda sürümü).
    // Önce Any: boş listede Max hata verirdi
    public int GetMaxActiveGuestCount(int roomId)
    {
        using var context = new AppDbContext();
        var activeReservations = context.Reservations.Where(reservation => reservation.RoomId == roomId
            && (reservation.Status == ReservationStatus.Pending
                || reservation.Status == ReservationStatus.Confirmed
                || reservation.Status == ReservationStatus.CheckedIn));
        if (!activeReservations.Any())
        {
            return 0;
        }
        return activeReservations.Max(reservation => reservation.GuestCount);
    }

    // Seçilen özellikler AYNI context'ten alınır; böylece EF Core onları yeni kayıt sanmaz, sadece ara tabloya satır ekler
    public void AddWithAmenities(Room room, List<int> amenityIds)
    {
        using var context = new AppDbContext();
        room.Amenities = context.Amenities.Where(amenity => amenityIds.Contains(amenity.Id)).ToList();
        context.Rooms.Add(room);
        context.SaveChanges();
    }

    // Oda izlenen (tracked) olarak yüklenir, alanları ve özellik listesi değiştirilir.
    // EF Core ara tablodaki satırları kendisi siler/ekler (skip navigation)
    public void UpdateWithAmenities(Room room, List<int> amenityIds)
    {
        using var context = new AppDbContext();
        var existing = context.Rooms.Include(item => item.Amenities).First(item => item.Id == room.Id);
        existing.RoomNumber = room.RoomNumber;
        existing.Floor = room.Floor;
        existing.Status = room.Status;
        existing.Image = room.Image;
        existing.RoomTypeId = room.RoomTypeId;

        existing.Amenities.Clear();
        foreach (var amenity in context.Amenities.Where(amenity => amenityIds.Contains(amenity.Id)).ToList())
        {
            existing.Amenities.Add(amenity);
        }
        context.SaveChanges();
    }

    // Sadece durum sütununu günceller. Update(Room) kullanılmaz: o bütün alanları yazar ve özellik listesine (N:M) de dokunabilirdi;
    // Find ile izlenen nesnede EF Core yalnızca değişen alanı kaydeder
    public void UpdateStatus(int roomId, RoomStatus status)
    {
        using var context = new AppDbContext();
        var room = context.Rooms.Find(roomId);
        if (room != null)
        {
            room.Status = status;
            context.SaveChanges();
        }
    }
}
