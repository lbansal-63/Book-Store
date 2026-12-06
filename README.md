# BookStore - User Microservice (.NET 8)

User microservice for the **BookStore** e-commerce platform (designed alongside `BookStore-Books` and `BookStore-Billing` microservices).

## Run Locally (PostgreSQL + User Secrets)
1. Ensure PostgreSQL is running and configure your local secrets using .NET User Secrets:
```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=BookStoreUserDb;Username=postgres;Password=YOUR_DB_PASSWORD"
dotnet user-secrets set "Jwt:Key" "YOUR_SHARED_JWT_SECRET_MIN_32_CHARS"
dotnet user-secrets set "Smtp:Username" "your-email@gmail.com"
dotnet user-secrets set "Smtp:Password" "your-gmail-app-password"
dotnet user-secrets set "Smtp:FromEmail" "your-email@gmail.com"
```
2. Run the service (it will automatically create `BookStoreUserDb` tables on startup):
```bash
dotnet run
```
Then open Swagger UI at `/swagger` (e.g., `http://localhost:5268/swagger`).

## API Endpoints

### Authentication (`api/user`)
- `POST /api/user/register` — Register a new user (FullName, EmailId, Password, MobileNumber)
- `POST /api/user/login` — Login and receive a JWT Bearer token
- `POST /api/user/forgot-password` — Generate a password reset token
- `POST /api/user/reset-password` — Reset password with token

### User Profile (`api/user` — Requires JWT Bearer Token)
- `GET /api/user/profile` — Get logged-in user's personal details
- `PUT /api/user/profile` — Update FullName, MobileNumber, and optionally NewPassword
- `GET /api/user/{userId}` — Get user details by ID (for Books / Billing microservices)

### User Addresses (`api/user/addresses` — Requires JWT Bearer Token)
- `GET /api/user/addresses` — List all saved addresses for the logged-in user
- `GET /api/user/addresses/{addressId}` — Get a specific address by ID
- `POST /api/user/addresses` — Add a new address (`Type`: `Home`, `Work`, `Other`)
- `PUT /api/user/addresses/{addressId}` — Update an existing address
- `DELETE /api/user/addresses/{addressId}` — Delete an address

## Microservice Integration (For Books & Billing Services)
- **Shared JWT Validation:** Use the same `Jwt:Key`, `Jwt:Issuer` (`BookStore.UserService`), and `Jwt:Audience` (`BookStore.Microservices`) from `appsettings.json` in your `Books` and `Billing` services so tokens issued here work seamlessly across all 3 microservices.
- **User ID Claim:** `ClaimTypes.NameIdentifier` (`sub`) contains the integer `UserId`.
