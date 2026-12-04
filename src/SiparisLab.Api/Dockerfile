# Derleme aşaması: SDK imajı (büyük), yalnızca derlemek için
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Bütün projelerin ortak ayarları; restore'dan önce gerekli
COPY Directory.Build.props ./

# Önce yalnızca .csproj dosyaları: paketler değişmedikçe restore katmanı önbellekten gelir
COPY src/SiparisLab.Domain/SiparisLab.Domain.csproj src/SiparisLab.Domain/
COPY src/SiparisLab.Application/SiparisLab.Application.csproj src/SiparisLab.Application/
COPY src/SiparisLab.Infrastructure/SiparisLab.Infrastructure.csproj src/SiparisLab.Infrastructure/
COPY src/SiparisLab.Api/SiparisLab.Api.csproj src/SiparisLab.Api/
RUN dotnet restore src/SiparisLab.Api/SiparisLab.Api.csproj

# Sonra kaynak kod
COPY src/ src/
RUN dotnet publish src/SiparisLab.Api/SiparisLab.Api.csproj -c Release -o /app --no-restore

# Çalışma aşaması: yalnızca çalıştırma imajı (küçük), SDK yok
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "SiparisLab.Api.dll"]