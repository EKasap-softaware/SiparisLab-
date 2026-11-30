// src/SiparisLab.Api/EszamanlilikHatasiIsleyici.cs
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace SiparisLab.Api;

// Aynı kayıt iki istek tarafından aynı anda değiştirilirse EF ikincisini reddeder.
// Bunu 500 yerine "409 Conflict: tekrar dene" olarak döndürürüz.
public class EszamanlilikHatasiIsleyici : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        if (exception is not DbUpdateConcurrencyException)
            return false;

        httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
        await httpContext.Response.WriteAsJsonAsync(
            new { hata = "Sipariş başka bir işlem tarafından değiştirildi. Tekrar dene." }, ct);
        return true;
    }
}
