using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application;
using SiparisLab.Domain;
using SiparisLab.Web.Models;

namespace SiparisLab.Web.Controllers;

public class SiparislerController : Controller
{
    private readonly SiparisSorguServisi _sorgu;

    public SiparislerController(SiparisSorguServisi sorgu)
    {
        _sorgu = sorgu;
    }

    // GET /Siparisler  veya  /Siparisler?durum=Odendi
    public async Task<IActionResult> Index(SiparisDurumu? durum, CancellationToken ct)
    {
        var siparisler = await _sorgu.ListeleAsync(durum, ct);

        var model = siparisler
            .Select(s => new SiparisSatiriViewModel(s.Id, s.MusteriAdi, s.Tutar, s.Durum, s.OlusturmaTarihi))
            .ToList();

        ViewData["SeciliDurum"] = durum;
        return View(model);
    }
}