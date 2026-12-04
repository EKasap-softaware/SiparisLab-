# Derleme aşaması
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Bütün projelerin ortak ayarları; restore'dan önce gerekli
COPY Directory.Build.props ./

COPY src/SiparisLab.Domain/SiparisLab.Domain.csproj src/SiparisLab.Domain/
COPY src/SiparisLab.Application/SiparisLab.Application.csproj src/SiparisLab.Application/
COPY src/SiparisLab.Infrastructure/SiparisLab.Infrastructure.csproj src/SiparisLab.Infrastructure/
COPY src/SiparisLab.Web/SiparisLab.Web.csproj src/SiparisLab.Web/
RUN dotnet restore src/SiparisLab.Web/SiparisLab.Web.csproj

COPY src/ src/
RUN dotnet publish src/SiparisLab.Web/SiparisLab.Web.csproj -c Release -o /app --no-restore

# Çalışma aşaması: SDK yok, root olmayan kullanıcı
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "SiparisLab.Web.dll"]
