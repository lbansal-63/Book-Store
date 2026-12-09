# BookStore Microservices (.NET 8 + Ocelot API Gateway + Clean Architecture)

Monorepo for the **BookStore** microservices platform:

```text
src/
├── ApiGateway/
│   └── BookStore.ApiGateway/           (Ocelot API Gateway on http://localhost:5000)
├── Services/
│   ├── User/                           (Clean Architecture: API, Application, Domain, Infrastructure — http://localhost:5268)
│   ├── Books/                          (Clean Architecture: API, Application, Domain, Infrastructure — http://localhost:5270)
│   └── Billing/                        (Clean Architecture: API, Application, Domain, Infrastructure — http://localhost:5272)
└── Shared/
tests/
```

## Ocelot Gateway Routes (`src/ApiGateway/BookStore.ApiGateway/ocelot.json`)
- `/api/user/{everything}` → `http://localhost:5268/api/user/{everything}` (**User Service**)
- `/api/books/{everything}` → `http://localhost:5270/api/books/{everything}` (**Books Service**)
- `/api/billing/{everything}` → `http://localhost:5272/api/billing/{everything}` (**Billing Service**)

## Run Locally (PostgreSQL + User Secrets)
1. Configure local secrets for User Service, Books Service, and Billing Service (use the **same** `Jwt:Key` in all three):
```bash
dotnet user-secrets --project src/Services/User/BookStore.UserService.API set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=BookStoreUserDb;Username=postgres;Password=YOUR_DB_PASSWORD"
dotnet user-secrets --project src/Services/User/BookStore.UserService.API set "Jwt:Key" "YOUR_SHARED_JWT_SECRET_MIN_32_CHARS"
dotnet user-secrets --project src/Services/User/BookStore.UserService.API set "Smtp:Username" "your-email@gmail.com"
dotnet user-secrets --project src/Services/User/BookStore.UserService.API set "Smtp:Password" "your-gmail-app-password"
dotnet user-secrets --project src/Services/User/BookStore.UserService.API set "Smtp:FromEmail" "your-email@gmail.com"

dotnet user-secrets --project src/Services/Books/BookStore.BooksService.API set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=BookStoreBookDb;Username=postgres;Password=YOUR_DB_PASSWORD"
dotnet user-secrets --project src/Services/Books/BookStore.BooksService.API set "Jwt:Key" "YOUR_SHARED_JWT_SECRET_MIN_32_CHARS"

dotnet user-secrets --project src/Services/Billing/BookStore.BillingService.API set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=BookStoreBillingDb;Username=postgres;Password=YOUR_DB_PASSWORD"
dotnet user-secrets --project src/Services/Billing/BookStore.BillingService.API set "Jwt:Key" "YOUR_SHARED_JWT_SECRET_MIN_32_CHARS"
```
2. Open `BookStore.slnx` in Visual Studio and configure **Multiple Startup Projects** (`BookStore.ApiGateway` + `BookStore.UserService.API` + `BookStore.BooksService.API` + `BookStore.BillingService.API`), or run from CLI:
```bash
dotnet run --project src/Services/User/BookStore.UserService.API
dotnet run --project src/Services/Books/BookStore.BooksService.API
dotnet run --project src/Services/Billing/BookStore.BillingService.API
dotnet run --project src/ApiGateway/BookStore.ApiGateway
```
- **User Service Swagger:** `http://localhost:5268/swagger`
- **Books Service Swagger:** `http://localhost:5270/swagger`
- **Billing Service Swagger:** `http://localhost:5272/swagger`
- **Ocelot API Gateway:** `http://localhost:5000/swagger` (`/api/user/...`, `/api/books/...`, `/api/billing/...`)
