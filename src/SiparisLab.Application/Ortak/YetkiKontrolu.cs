using SiparisLab.Application.Interfaces;
using SiparisLab.Domain.Ortak;

namespace SiparisLab.Application.Ortak;

public static class YetkiKontrolu
{
    // Asıl kontrol burada: controller'daki [Authorize] unutulsa bile yönetici işi yönetici dışında yapılamaz.
    public static void AdminOlmali(this IAktifKullanici kullanici)
    {
        if (!kullanici.AdminMi)
            throw new YetkiHatasi("Bu işlemi yalnızca yönetici yapabilir.");
    }
}
