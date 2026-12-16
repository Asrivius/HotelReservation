// Mümin Yılmazer — Ortak Çekirdek

using System.Linq.Expressions; // Expression<Func<T, bool>> — koşul parametresi (14 Aralık dersi)
using HotelReservation.Data;
using HotelReservation.Interfaces;
using HotelReservation.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Repositories;

// Tüm tablolar için ortak CRUD işlemleri (6_Jenerik + 11_CRUD); her işlem kendi kısa ömürlü context'ini açar.
// Kural: Update'e giden nesnenin ilişkileri yüklenmemiş olmalı: ya GetById ile alınır ya da formda kontrollerden yeni kurulur.
// İlişkiler yüklüyse EF Core onları da güncellemeye çalışır.
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    // Tablodaki tüm kayıtlar; virtual → özel repository ezebilir: RoomTypeRepository ada göre sıralar (5_Çok Biçimlilik)
    public virtual List<T> GetAll()
    {
        using var context = new AppDbContext();
        return context.Set<T>().AsNoTracking().ToList(); // Set<T>(): DbSet'in jenerik hali — T hangi entity ise onun tablosu
    }

    // Id ile tek kayıt; Find önce birincil anahtarla arar (11_CRUD Read-Tekil)
    public virtual T? GetById(int id)
    {
        using var context = new AppDbContext();
        return context.Set<T>().Find(id);
    }

    // Yeni kayıt ekler (11_CRUD Create)
    public void Add(T entity)
    {
        using var context = new AppDbContext();
        context.Set<T>().Add(entity);
        context.SaveChanges();
    }

    // Var olan kaydı günceller (11_CRUD Update)
    public void Update(T entity)
    {
        using var context = new AppDbContext();
        context.Set<T>().Update(entity);
        context.SaveChanges();
    }

    // Kaydı bulursa siler (11_CRUD Delete); bağlı kayıt kontrolü Manager'da yapılır
    public void Delete(int id)
    {
        using var context = new AppDbContext();
        var entity = context.Set<T>().Find(id);
        if (entity != null)
        {
            context.Set<T>().Remove(entity);
            context.SaveChanges();
        }
    }

    // Koşula uyan kayıt var mı? Koşul lambda olarak gelir; Expression olduğu için EF Core onu SQL'e çevirir.
    // protected: LINQ koşulları repository'lerin içinde kalsın, Manager adı belli metotları çağırsın
    protected bool Exists(Expression<Func<T, bool>> condition)
    {
        using var context = new AppDbContext();
        return context.Set<T>().Any(condition); // Any ilk eşleşmede durur; Count() > 0 gibi hepsini saymaz
    }
}
