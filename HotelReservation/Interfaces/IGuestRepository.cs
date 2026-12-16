// Mümin Yılmazer — Rezervasyon Modülü

using HotelReservation.Models;

namespace HotelReservation.Interfaces;

// Misafir tablosuna özel sorgular; ortak CRUD IRepository<Guest>'ten gelir (arayüz kalıtımı — 11_Interface)
public interface IGuestRepository : IRepository<Guest>
{
    // Grid satırları: adında, soyadında, kimlik no'sunda veya telefonunda metin geçen misafirler; metin boşsa hepsi
    List<GuestListItem> Search(string text);

    // Aynı kimlik numaralı başka misafir var mı? (güncellemede misafirin kendisi hariç tutulur)
    bool IdentityNumberExists(string identityNumber, int excludeGuestId);

    // Misafirin rezervasyonu var mı? (silme kuralı için)
    bool HasReservations(int guestId);
}
