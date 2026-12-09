FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Primero los .csproj: así el restore queda en caché si solo cambias código
COPY FazSeller.Domain/FazSeller.Domain.csproj                 FazSeller.Domain/
COPY FazSeller.Application/FazSeller.Application.csproj       FazSeller.Application/
COPY FazSeller.Infrastructure/FazSeller.Infrastructure.csproj FazSeller.Infrastructure/
COPY FazSeller.Api/FazSeller.Api.csproj                       FazSeller.Api/
RUN dotnet restore FazSeller.Api/FazSeller.Api.csproj

COPY . .
RUN dotnet publish FazSeller.Api/FazSeller.Api.csproj \
    -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "FazSeller.Api.dll"]