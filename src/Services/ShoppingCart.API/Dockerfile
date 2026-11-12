FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY src/Services/ShoppingCart.API/ShoppingCart.API.csproj src/Services/ShoppingCart.API/
RUN dotnet restore src/Services/ShoppingCart.API/ShoppingCart.API.csproj
COPY src/Services/ShoppingCart.API/ src/Services/ShoppingCart.API/
RUN dotnet publish src/Services/ShoppingCart.API/ShoppingCart.API.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "ShoppingCart.API.dll"]
