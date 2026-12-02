// src/SiparisLab.Api/Kimlik/BearerGuvenlikSemasi.cs
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;

namespace SiparisLab.Api;

// OpenAPI belgesine "bu Api Bearer token ister" bilgisini ekler.
// Scalar bunu görünce sayfaya token yapıştırma alanı koyar; her istek "Authorization: Bearer ..." ile gider.
internal sealed class BearerGuvenlikSemasi : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument belge, OpenApiDocumentTransformerContext baglam, CancellationToken ct)
    {
        var sema = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "POST /api/hesap/giris ile aldığın token'ı yapıştır."
        };

        belge.Components ??= new OpenApiComponents();
        belge.Components.SecuritySchemes["Bearer"] = sema;
        belge.SecurityRequirements.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }] = []
        });
        return Task.CompletedTask;
    }
}
