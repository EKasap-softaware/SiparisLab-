// src/SiparisLab.Api/EszamanlilikHatasiIsleyici.cs
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SiparisLab.Api;

// Aynı kayıt iki istek tarafından aynı anda değiştirilirse EF ikincisini reddeder (xmin).
// Bunu 500 yerine "409 Conflict: tekrar dene" olarak, ProblemDetails biçiminde döndürürüz.
public class EszamanlilikHatasiIsleyici : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetails;

    public EszamanlilikHatasiIsleyici(IProblemDetailsService problemDetails)
    {
        _problemDetails = problemDetails;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        if (exception is not DbUpdateConcurrencyException)
            return false;

        httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Eşzamanlılık çakışması",
                Detail = "Sipariş başka bir işlem tarafından değiştirildi. Tekrar dene."
            }
        });
    }
}
