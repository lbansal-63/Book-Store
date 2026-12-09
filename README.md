# BookStore - User Microservice (.NET 8 Clean Architecture)

User microservice for the **BookStore** e-commerce platform (designed alongside `BookStore-Books` and `BookStore-Billing` microservices), structured using **Clean Architecture**:

- `src/BookStore.UserService.Domain` — Entities, Enums, Repository Interfaces (zero external dependencies)
- `src/BookStore.UserService.Application` — DTOs, Service Interfaces, Use-Case Services (`UserService`, `AddressService`), DI
- `src/BookStore.UserService.Infrastructure` — EF Core (`UserDbContext` + PostgreSQL), Repositories, JWT `TokenService`, `BcryptPasswordHasher`, MailKit `SmtpEmailService`
- `src/BookStore.UserService.API` — Controllers, Swagger UI, JWT Authentication, `Program.cs`

## Run Locally (PostgreSQL + User Secrets)
1. Ensure PostgreSQL is running and configure your local secrets using .NET User Secrets:
```bash
dotnet user-secrets --project src/BookStore.UserService.API set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=BookStoreUserDb;Username=postgres;Password=YOUR_DB_PASSWORD"
dotnet user-secrets --project src/BookStore.UserService.API set "Jwt:Key" "YOUR_SHARED_JWT_SECRET_MIN_32_CHARS"
dotnet user-secrets --project src/BookStore.UserService.API set "Smtp:Username" "your-email@gmail.com"
dotnet user-secrets --project src/BookStore.UserService.API set "Smtp:Password" "your-gmail-app-password"
dotnet user-secrets --project src/BookStore.UserService.API set "Smtp:FromEmail" "your-email@gmail.com"
```
2. Open `BookStore.UserService.slnx` in Visual Studio and press **F5** (or run from CLI):
```bash
dotnet run --project src/BookStore.UserService.API
```
Then open Swagger UI at `http://localhost:5268/swagger`.

## API Endpoints

### Authentication (`api/user`)
- `POST /api/user/register` — Register a new user (`FullName`, `EmailId`, `Password`, `MobileNumber`)
- `POST /api/user/login` — Login and receive a JWT Bearer token
- `POST /api/user/forgot-password` — Email a password reset token to the registered email
- `POST /api/user/reset-password` — Reset password using `ResetToken` and `NewPassword`

### User Profile (`api/user` — Requires JWT Bearer Token)
- `GET /api/user/profile` — Get logged-in user's personal details
- `PUT /api/user/profile` — Update `FullName`, `MobileNumber`, and optionally `NewPassword`
- `GET /api/user/{userId}` — Get user details by ID (for Books / Billing microservices)

### User Addresses (`api/user/addresses` — Requires JWT Bearer Token)
- `GET /api/user/addresses` — List all saved addresses for the logged-in user
- `GET /api/user/addresses/{addressId}` — Get a specific address by ID
- `POST /api/user/addresses` — Add a new address (`Type`: `Home`, `Work`, `Other`)
- `PUT /api/user/addresses/{addressId}` — Update an existing address
- `DELETE /api/user/addresses/{addressId}` — Delete an address
