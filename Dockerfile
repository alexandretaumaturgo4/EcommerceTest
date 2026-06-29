# ---- build ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copia primeiro os .csproj/.slnx para aproveitar o cache de restore.
COPY Ecommerce.slnx ./
COPY src/Ecommerce.Domain/Ecommerce.Domain.csproj src/Ecommerce.Domain/
COPY src/Ecommerce.Application/Ecommerce.Application.csproj src/Ecommerce.Application/
COPY src/Ecommerce.Infrastructure/Ecommerce.Infrastructure.csproj src/Ecommerce.Infrastructure/
COPY src/Ecommerce.Api/Ecommerce.Api.csproj src/Ecommerce.Api/
COPY tests/Ecommerce.Application.Tests/Ecommerce.Application.Tests.csproj tests/Ecommerce.Application.Tests/
RUN dotnet restore Ecommerce.slnx

# Copia o resto e publica a API.
COPY . .
RUN dotnet publish src/Ecommerce.Api/Ecommerce.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# ---- runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Pasta para o arquivo do SQLite (montada como volume no compose).
RUN mkdir -p /app/data

COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "Ecommerce.Api.dll"]
