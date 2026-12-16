// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Data;
using HotelReservation.Helpers;
using HotelReservation.Interfaces;
using HotelReservation.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Repositories;

// Hizmet tablosu: ortak CRUD Repository<Service>'ten, özel sorgular kendi arayüzünden
public class ServiceRepository : Repository<Service>, IServiceRepository
{
    // Hizmetler grid'inin satırları (pasifler dahil), ada göre sıralı.
    // Select sadece gereken sütunları çeker; entity dönmediği için AsNoTracking gerekmez
    public List<ServiceListItem> GetList()
    {
        using var context = new AppDbContext();
        return context.Services
            .OrderBy(service => service.Name)
            .Select(service => new ServiceListItem
            {
                Id = service.Id,
                Name = service.Name,
                CategoryText = service.Category.ToDisplayText(), // Satırlar geldikten sonra bellekte çalışır
                UnitPrice = service.UnitPrice,
                ActiveText = service.IsActive.ToDisplayText()
            })
            .ToList();
    }

    // Sadece aktif hizmetler, ada göre sıralı (rezervasyona hizmet eklerken ComboBox'ta gösterilecek)
    public List<Service> GetActive()
    {
        using var context = new AppDbContext();
        return context.Services
            .Where(service => service.IsActive)
            .OrderBy(service => service.Name)
            .AsNoTracking()
            .ToList();
    }

    // Hizmet en az bir hizmet satırında geçiyor mu?
    public bool IsSold(int serviceId)
    {
        using var context = new AppDbContext();
        return context.ReservationServices.Any(line => line.ServiceId == serviceId);
    }

    // Aynı adlı başka hizmet var mı? SQL Server'ın varsayılan sıralaması büyük/küçük harfe duyarsız
    public bool NameExists(string name, int excludeServiceId)
        => Exists(service => service.Name == name && service.Id != excludeServiceId);
}
