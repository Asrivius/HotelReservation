// Arda Çağdaş Elmalı — Oda Modülü

using HotelReservation.Data;
using HotelReservation.Helpers;
using HotelReservation.Interfaces;
using HotelReservation.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Repositories;

// Oda tipi tablosu: ortak CRUD Repository<RoomType>'dan, özel sorgular kendi arayüzünden (sınıf + arayüz birlikte)
public class RoomTypeRepository : Repository<RoomType>, IRoomTypeRepository
{
    // ComboBox'lar için oda tipleri, ada göre sıralı (override — 5_Çok Biçimlilik)
    public override List<RoomType> GetAll()
    {
        using var context = new AppDbContext();
        return context.RoomTypes
            .OrderBy(roomType => roomType.Name)
            .AsNoTracking()
            .ToList();
    }

    // Oda tipleri grid'inin satırları, ada göre sıralı. Select sadece gereken sütunları çeker; entity dönmediği için AsNoTracking gerekmez
    public List<RoomTypeListItem> GetList()
    {
        using var context = new AppDbContext();
        return context.RoomTypes
            .OrderBy(roomType => roomType.Name)
            .Select(roomType => new RoomTypeListItem
            {
                Id = roomType.Id,
                Name = roomType.Name,
                CategoryText = roomType.Category.ToDisplayText(), // Satırlar geldikten sonra bellekte çalışır
                BasePrice = roomType.BasePrice,
                MaxGuests = roomType.MaxGuests,
                Description = roomType.Description
            })
            .ToList();
    }

    // Bu tipe bağlı en az bir oda var mı?
    public bool HasRooms(int roomTypeId)
    {
        using var context = new AppDbContext();
        return context.Rooms.Any(room => room.RoomTypeId == roomTypeId);
    }

    // Aynı adlı başka tip var mı? SQL Server'ın varsayılan sıralaması büyük/küçük harfe duyarsız: "suit" ile "Suit" aynı sayılır
    public bool NameExists(string name, int excludeRoomTypeId)
        => Exists(roomType => roomType.Name == name && roomType.Id != excludeRoomTypeId);

    // Aktif rezervasyonlardaki en büyük kişi sayısı. Önce Any: boş listede Max hata verirdi
    public int GetMaxActiveGuestCount(int roomTypeId)
    {
        using var context = new AppDbContext();
        var activeReservations = context.Reservations.Where(reservation => reservation.Room.RoomTypeId == roomTypeId
            && (reservation.Status == ReservationStatus.Pending
                || reservation.Status == ReservationStatus.Confirmed
                || reservation.Status == ReservationStatus.CheckedIn));
        if (!activeReservations.Any())
        {
            return 0;
        }
        return activeReservations.Max(reservation => reservation.GuestCount);
    }
}
