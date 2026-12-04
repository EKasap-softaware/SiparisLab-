# Derleme aşaması: SDK imajı (büyük), yalnızca derlemek için
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Bütün projelerin ortak ayarları; restore'dan önce gerekli
COPY Directory.Build.props ./

# Önce yalnızca .csproj dosyaları: paketler değişmedikçe restore katmanı önbellekten gelir
COPY src/SiparisLab.Domain/SiparisLab.Domain.csproj src/SiparisLab.Domain/
COPY src/SiparisLab.Application/SiparisLab.Application.csproj src/SiparisLab.Application/
COPY src/SiparisLab.Infrastructure/SiparisLab.Infrastructure.csproj src/SiparisLab.Infrastructure/
COPY src/SiparisLab.Worker/SiparisLab.Worker.csproj src/SiparisLab.Worker/
RUN dotnet restore src/SiparisLab.Worker/SiparisLab.Worker.csproj

# Sonra kaynak kod
COPY src/ src/
RUN dotnet publish src/SiparisLab.Worker/SiparisLab.Worker.csproj -c Release -o /app --no-restore

# Çalışma aşaması: Worker web sunucusu değil ama Infrastructure, ASP.NET Core çatısına (Identity, HttpContext)
# referans veriyor; yalnızca "runtime" imajında uygulama açılmaz.
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "SiparisLab.Worker.dll"]
