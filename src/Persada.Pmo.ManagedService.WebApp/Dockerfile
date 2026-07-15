# -------- build stage --------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# copy solution and repository files
COPY . .

# restore
RUN dotnet restore src/Persada.Pmo.ManagedService.WebApp/Persada.Pmo.ManagedService.WebApp.csproj

# publish
RUN dotnet publish src/Persada.Pmo.ManagedService.WebApp/Persada.Pmo.ManagedService.WebApp.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# -------- runtime stage --------
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

# Install missing Kerberos GSS-API library
RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*

ENV ASPNETCORE_URLS=http://0.0.0.0:9091
EXPOSE 9091

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Persada.Pmo.ManagedService.WebApp.dll"]
