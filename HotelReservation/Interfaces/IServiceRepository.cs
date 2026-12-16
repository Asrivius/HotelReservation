// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Models;

namespace HotelReservation.Interfaces;

// Hizmet tablosuna özel sorgular; ortak CRUD IRepository<Service>'ten gelir (arayüz kalıtımı — 11_Interface)
public interface IServiceRepository : IRepository<Service>
{
    // Hizmetler grid'inin satırları (pasifler dahil), ada göre sıralı
    List<ServiceListItem> GetList();

    // Sadece aktif hizmetler (rezervasyona eklenebilenler)
    List<Service> GetActive();

    // Hizmet en az bir rezervasyona satılmış mı? (silme kuralı için)
    bool IsSold(int serviceId);

    // Aynı adlı başka hizmet var mı? (güncellemede hizmetin kendisi hariç tutulur)
    bool NameExists(string name, int excludeServiceId);
}
