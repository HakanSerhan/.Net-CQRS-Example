# E-Commerce CQRS .NET Web API

Modern e-ticaret backend sistemi. Clean Architecture ve CQRS pattern ile gelistirilmis, production-ready .NET 8 Web API.

## Teknoloji Stack

| Katman | Teknoloji |
|--------|-----------|
| Framework | .NET 8 Web API |
| Architecture | Clean Architecture + CQRS |
| ORM | Entity Framework Core 8 |
| Database | PostgreSQL |
| Caching | Redis |
| Validation | FluentValidation |
| Mediator | MediatR |
| Logging | Serilog + Elasticsearch + Kibana |
| Auth | JWT Bearer Token |
| API Docs | Swagger/OpenAPI |
| Containerization | Docker + Docker Compose |

## Proje Yapisi

```
ECommerce/
├── src/
│   ├── ECommerce.Domain/           # Domain Layer (Entities, Interfaces)
│   ├── ECommerce.Application/      # Application Layer (CQRS, Validators)
│   ├── ECommerce.Infrastructure/   # Infrastructure Layer (EF Core, Redis)
│   └── ECommerce.WebAPI/           # Presentation Layer (Controllers)
├── tests/
├── docker-compose.yml
└── ECommerce.sln
```

## Hizli Baslangic

### Gereksinimler

- .NET 8 SDK
- Docker & Docker Compose
- PostgreSQL (veya Docker ile)
- Redis (veya Docker ile)

### Docker ile Calistirma

```bash
# Tum servisleri baslat
docker-compose up -d

# API: http://localhost:5000
# Swagger: http://localhost:5000/swagger
# Kibana: http://localhost:5601
# PgAdmin: http://localhost:5050
```

### Lokal Gelistirme

```bash
# Veritabanini olustur
dotnet ef database update --project src/ECommerce.Infrastructure --startup-project src/ECommerce.WebAPI

# API'yi calistir
dotnet run --project src/ECommerce.WebAPI
```

## API Endpoints

### Authentication
- `POST /api/customers/register` - Kayit ol
- `POST /api/customers/login` - Giris yap
- `GET /api/customers/profile` - Profil bilgisi

### Products
- `GET /api/products` - Urun listesi (pagination, filtering)
- `GET /api/products/{id}` - Urun detay
- `POST /api/products` - Yeni urun olustur
- `PUT /api/products/{id}` - Urun guncelle
- `DELETE /api/products/{id}` - Urun sil

### Categories
- `GET /api/categories` - Kategori listesi
- `GET /api/categories/{id}` - Kategori detay
- `POST /api/categories` - Yeni kategori
- `PUT /api/categories/{id}` - Kategori guncelle

### Cart
- `GET /api/cart` - Sepet getir
- `POST /api/cart/items` - Sepete urun ekle
- `PUT /api/cart/items/{id}` - Sepet item guncelle
- `DELETE /api/cart/items/{id}` - Sepetten cikar

### Orders
- `GET /api/orders` - Siparis listesi
- `GET /api/orders/{id}` - Siparis detay
- `POST /api/orders` - Siparis olustur
- `PUT /api/orders/{id}/status` - Siparis durumu guncelle

### Payments
- `POST /api/payments` - Odeme baslat
- `GET /api/payments/{id}` - Odeme durumu

### Stocks
- `GET /api/stocks/product/{productId}` - Stok bilgisi
- `PUT /api/stocks` - Stok guncelle

## Yapilandirma

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=ECommerceDb;Username=postgres;Password=postgres",
    "Redis": "localhost:6379"
  },
  "JwtSettings": {
    "SecretKey": "YourSecretKey",
    "Issuer": "ECommerce.API",
    "Audience": "ECommerce.Client",
    "ExpirationMinutes": "60"
  },
  "ElasticSearch": {
    "Uri": "http://localhost:9200",
    "Username": "elastic",
    "Password": "changeme"
  }
}
```

## Best Practices

### CQRS Pattern
- Commands: Veri degistiren islemler (Create, Update, Delete)
- Queries: Veri okuyan islemler (Get, List)
- Her command/query icin ayri handler

### FluentValidation
- Her command icin validator class
- MediatR pipeline behavior ile otomatik validasyon

### Redis Caching
- Product listesi: 5 dakika cache
- Category listesi: 30 dakika cache
- Cache invalidation on write operations

### Serilog + ELK Stack
- Structured logging
- Request/Response logging middleware
- Correlation ID tracking
- Kibana ile merkezi log yonetimi

## Docker Servisleri

| Servis | Port | Aciklama |
|--------|------|----------|
| ecommerce-api | 5000 | .NET 8 Web API |
| postgres | 5432 | PostgreSQL 16 |
| redis | 6379 | Redis 7 |
| elasticsearch | 9200 | Elasticsearch 8 |
| kibana | 5601 | Kibana 8 |
| pgadmin | 5050 | PostgreSQL Admin |

## Lisans

MIT

