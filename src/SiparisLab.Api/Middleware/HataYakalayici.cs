using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiparisLab.Domain.Ortak;

namespace SiparisLab.Api.Middleware;

// Bilinen hataları HTTP koduna çevirir. Gövde standart ProblemDetails (RFC 9457): istemci her hatayı aynı biçimde okur.
// 400: iş kuralı bozuldu. 403: kim olduğu belli ama izni yok (401'i JWT katmanı döner). 409: aynı anda değiştirildi.
public class HataYakalayici : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetails;

    public HataYakalayici(IProblemDetailsService problemDetails)
    {
        _problemDetails = problemDetails;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        (int Kod, string Baslik, string Detay)? cevap = exception switch
        {
            DomainHatasi hata => (StatusCodes.Status400BadRequest, "İş kuralı ihlali", hata.Message),
            YetkiHatasi hata => (StatusCodes.Status403Forbidden, "Yetki yok", hata.Message),
            // EF, xmin değiştiyse ikinci kaydı reddeder.
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "Eşzamanlılık çakışması",
                "Sipariş başka bir işlem tarafından değiştirildi. Tekrar dene."),
            _ => null   // bilinmeyen hata: 500
        };

        if (cevap is not { } c)
            return false;

        httpContext.Response.StatusCode = c.Kod;
        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails { Status = c.Kod, Title = c.Baslik, Detail = c.Detay }
        });
    }
}
