// Mümin Yılmazer — Rezervasyon Modülü

using HotelReservation.Data;
using HotelReservation.Interfaces;
using HotelReservation.Models;

namespace HotelReservation.Repositories;

// Misafir tablosu: ortak CRUD Repository<Guest>'ten, özel sorgular kendi arayüzünden
public class GuestRepository : Repository<Guest>, IGuestRepository
{
    private const string EmptyText = "-"; // Opsiyonel alan boşsa grid'de görünen metin
    private const string DateFormat = "dd.MM.yyyy";

    // Misafirler grid'inin ve rezervasyon formundaki ComboBox'ın satırları, soyada sonra ada göre sıralı.
    // Select sadece gereken sütunları çeker; entity dönmediği için AsNoTracking gerekmez
    public List<GuestListItem> Search(string text)
    {
        using var context = new AppDbContext();
        return FilterGuests(context, text)
            .OrderBy(guest => guest.LastName)
            .ThenBy(guest => guest.FirstName)
            .Select(guest => new GuestListItem
            {
                Id = guest.Id,
                FullName = guest.FirstName + " " + guest.LastName, // FullName tabloda yok ([NotMapped]), sorguda birleştirilir
                IdentityNumber = guest.IdentityNumber,
                Phone = guest.Phone,
                Email = string.IsNullOrWhiteSpace(guest.Email) ? EmptyText : guest.Email,
                BirthDateText = guest.BirthDate.HasValue ? guest.BirthDate.Value.ToString(DateFormat) : EmptyText // DateTime? → önce HasValue
            })
            .ToList(); // Sorgu burada çalışır
    }

    // Arama koşulu (11_CRUD Filtre → Where); metin boşsa hepsi. Sorgu ToList'e kadar veritabanına gitmez
    private static IQueryable<Guest> FilterGuests(AppDbContext context, string text)
    {
        IQueryable<Guest> query = context.Guests;
        if (text.Length > 0)
        {
            query = query.Where(guest => (guest.FirstName + " " + guest.LastName).Contains(text) // "Ayşe Yılmaz" yazılınca da bulsun
                || guest.IdentityNumber.Contains(text)
                || guest.Phone.Contains(text));
        }
        return query;
    }

    // Aynı kimlik numaralı başka misafir var mı? Yeni misafirde excludeGuestId = 0
    public bool IdentityNumberExists(string identityNumber, int excludeGuestId)
        => Exists(guest => guest.IdentityNumber == identityNumber && guest.Id != excludeGuestId);

    // Misafirin en az bir rezervasyonu var mı?
    public bool HasReservations(int guestId)
    {
        using var context = new AppDbContext();
        return context.Reservations.Any(reservation => reservation.GuestId == guestId);
    }
}
