// Mümin Yılmazer — Ortak Çekirdek

using HotelReservation.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Data;

// Veritabanı ile uygulama arasındaki köprü (5_Wnd_EF_CORE); her işlemde kısa ömürlü olarak oluşturulur
public class AppDbContext : DbContext
{
    private readonly string _connectionString;

    // Normal kullanım: ConnectionSettings'in bulduğu sunucuya bağlanır (constructor overloading — 3_OOP)
    public AppDbContext() : this(ConnectionSettings.ConnectionString)
    {
    }

    // Overload: belirli bir bağlantı cümlesiyle (sunucu denemesinde master veritabanı için)
    public AppDbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    // Her DbSet bir tablodur; tablo adı property adıdır.
    // AmenityRoom ara tablosu için DbSet yok: Room ↔ Amenity skip navigation'ından EF Core kendisi kurar
    public DbSet<RoomType> RoomTypes { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Amenity> Amenities { get; set; }
    public DbSet<Guest> Guests { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<ReservationService> ReservationServices { get; set; }
    public DbSet<Invoice> Invoices { get; set; }

    // Bağlantı cümlesini EF Core'a verir
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(_connectionString);
    }

    // Bağlı kaydı olan ana kaydın silinmesini veritabanı seviyesinde engeller (varsayılan cascade yerine Restrict).
    // [DERS DIŞI] Fluent API — OnDelete(DeleteBehavior.Restrict) — Neden: silme kuralını veritabanı seviyesinde de garanti etmek (10_Nav_Props'taki Cascade/ClientSetNull tablosunun uygulaması)
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>()
            .HasOne(room => room.RoomType)
            .WithMany(roomType => roomType.Rooms)
            .OnDelete(DeleteBehavior.Restrict); // Bağlı oda varsa oda tipi silinemez

        modelBuilder.Entity<Reservation>()
            .HasOne(reservation => reservation.Room)
            .WithMany(room => room.Reservations)
            .OnDelete(DeleteBehavior.Restrict); // Rezervasyonu olan oda silinemez

        modelBuilder.Entity<Reservation>()
            .HasOne(reservation => reservation.Guest)
            .WithMany(guest => guest.Reservations)
            .OnDelete(DeleteBehavior.Restrict); // Rezervasyonu olan misafir silinemez

        modelBuilder.Entity<ReservationService>()
            .HasOne(line => line.Service)
            .WithMany(service => service.ReservationServices)
            .OnDelete(DeleteBehavior.Restrict); // Satılmış hizmet silinmez, pasife alınır
    }
}
