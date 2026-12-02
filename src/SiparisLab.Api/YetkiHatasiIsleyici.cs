// src/SiparisLab.Api/YetkiHatasiIsleyici.cs
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application;

namespace SiparisLab.Api;

// Yetki hatası -> 403 Forbidden ("kim olduğunu biliyorum ama buna iznin yok").
// 401 Unauthorized'dan farkı: 401 "kim olduğunu bilmiyorum, giriş yap" demektir; onu JWT katmanı döner.
public class YetkiHatasiIsleyici : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetails;

    public YetkiHatasiIsleyici(IProblemDetailsService problemDetails)
    {
        _problemDetails = problemDetails;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        if (exception is not YetkiHatasi hata)
            return false;

        httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title = "Yetki yok",
                Detail = hata.Message
            }
        });
    }
}
