FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# 1) copy only csproj files, restore (cached layer)
COPY ProductService.Domain/*.csproj ProductService.Domain/
COPY ProductService.Infrastructure/*.csproj ProductService.Infrastructure/
COPY ProductService.Api/*.csproj ProductService.Api/
COPY ProductService.Application/*.csproj ProductService.Application/
RUN dotnet restore ProductService.Api/ProductService.Api.csproj

# 2) copy the rest and publish
COPY . .
RUN dotnet publish ProductService.Api/ProductService.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "ProductService.Api.dll"]