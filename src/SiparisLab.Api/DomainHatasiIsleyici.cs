// src/SiparisLab.Api/DomainHatasiIsleyici.cs
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Domain;

namespace SiparisLab.Api;

// İş kuralı ihlali -> 400. Gövde standart ProblemDetails (RFC 9457): { type, title, status, detail, traceId }.
// Böylece istemci her hatayı aynı biçimde okur; doğrulama hataları ve 500'ler de aynı biçimde döner.
public class DomainHatasiIsleyici : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetails;

    public DomainHatasiIsleyici(IProblemDetailsService problemDetails)
    {
        _problemDetails = problemDetails;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        if (exception is not DomainHatasi hata)
            return false;

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "İş kuralı ihlali",
                Detail = hata.Message
            }
        });
    }
}
