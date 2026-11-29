// src/SiparisLab.Api/DomainHatasiIsleyici.cs
using Microsoft.AspNetCore.Diagnostics;
using SiparisLab.Domain;

namespace SiparisLab.Api;

public class DomainHatasiIsleyici : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        if (exception is not DomainHatasi hata)
            return false;

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        await httpContext.Response.WriteAsJsonAsync(new { hata = hata.Message }, ct);
        return true;
    }
}