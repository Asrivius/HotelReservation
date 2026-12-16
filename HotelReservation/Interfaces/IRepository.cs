// Mümin Yılmazer — Ortak Çekirdek

using HotelReservation.Models;

namespace HotelReservation.Interfaces;

// Tüm tablolar için ortak CRUD sözleşmesi (6_Jenerik — IRepository<T> örneği)
// where T : BaseEntity → sadece Id'si olan entity'lerle çalışır
// ReservationService BaseEntity'den türemediği için bu arayüze girmez; rezervasyon üzerinden yönetilir
public interface IRepository<T> where T : BaseEntity
{
    // Tablodaki tüm kayıtları getirir
    List<T> GetAll();

    // Id ile tek kayıt getirir; bulamazsa null döner
    T? GetById(int id);

    // Yeni kayıt ekler
    void Add(T entity);

    // Var olan kaydı günceller
    void Update(T entity);

    // Id'si verilen kaydı siler
    void Delete(int id);
}
