FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY src/Services/Catalog.API/Catalog.API.csproj src/Services/Catalog.API/
RUN dotnet restore src/Services/Catalog.API/Catalog.API.csproj
COPY src/Services/Catalog.API/ src/Services/Catalog.API/
RUN dotnet publish src/Services/Catalog.API/Catalog.API.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Catalog.API.dll"]
