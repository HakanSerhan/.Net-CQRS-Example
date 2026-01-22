FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files and restore
COPY ["src/ECommerce.WebAPI/ECommerce.WebAPI.csproj", "src/ECommerce.WebAPI/"]
COPY ["src/ECommerce.Application/ECommerce.Application.csproj", "src/ECommerce.Application/"]
COPY ["src/ECommerce.Infrastructure/ECommerce.Infrastructure.csproj", "src/ECommerce.Infrastructure/"]
COPY ["src/ECommerce.Domain/ECommerce.Domain.csproj", "src/ECommerce.Domain/"]
RUN dotnet restore "src/ECommerce.WebAPI/ECommerce.WebAPI.csproj"

# Copy everything and build
COPY . .
WORKDIR "/src/src/ECommerce.WebAPI"
RUN dotnet build "ECommerce.WebAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ECommerce.WebAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ECommerce.WebAPI.dll"]

