# BookStore - Books Microservice (.NET 8)

Book microservice for the **BookStore** e-commerce platform, built with Clean Architecture (`API`, `Application`, `Domain`, `Infrastructure`) alongside `BookStore.UserService` and `BookStore.BillingService`, and routed through `BookStore.ApiGateway`.

---

## 1. Run Locally (PostgreSQL + User Secrets)

1. Ensure PostgreSQL is running and configure your local secrets using .NET User Secrets:
   ```bash
   dotnet user-secrets --project src/Services/Books/BookStore.BooksService.API set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=BookStoreBookDb;Username=postgres;Password=YOUR_DB_PASSWORD"
   dotnet user-secrets --project src/Services/Books/BookStore.BooksService.API set "Jwt:Key" "YOUR_SHARED_JWT_SECRET_MIN_32_CHARS"
   ```
   > **Important:** `Jwt:Key`, `Jwt:Issuer` (`BookStore.UserService`), and `Jwt:Audience` (`BookStore.Microservices`) must match `BookStore.UserService` so JWT tokens issued by `/api/user/login` are accepted here.

2. Run the service (tables in `BookStoreBookDb` are created automatically on startup via `EnsureCreated()`):
   ```bash
   dotnet run --project src/Services/Books/BookStore.BooksService.API
   ```
   - **Direct Base URL:** `http://localhost:5270`
   - **Swagger UI:** `http://localhost:5270/swagger`
   - **Via Ocelot API Gateway:** `http://localhost:5000/api/books/...`

---

## 2. Standard Response Envelope & Auth

All endpoints return the same `ApiResponse<T>` envelope as `BookStore.UserService`:
```json
{
  "success": true,
  "message": "Success",
  "data": { }
}
```

- **Authentication:** `Authorization: Bearer <JWT_TOKEN>`
- **User ID Claim:** `ClaimTypes.NameIdentifier` (`sub`) contains the integer `UserId`.
- **User Name Claim:** `ClaimTypes.Name` contains the user's `FullName`.

---

## 3. API Reference

### A. Books Catalog (`api/books`)

#### `GET /api/books` *(Public)*
List books with search, filtering, sorting, and pagination.

- **Query Parameters:**
  - `search` (string, optional) — Matches `Title` or `Author` (case-insensitive)
  - `category` (string, optional) — Exact category match (case-insensitive)
  - `minPrice` / `maxPrice` (decimal, optional) — Filters against effective price (`DiscountPrice ?? Price`)
  - `sortBy` (string, optional) — `price_asc`, `price_desc`, `title`, `rating`, `newest` (default)
  - `page` (int, default `1`)
  - `pageSize` (int, default `10`, max `100`)

#### `GET /api/books/categories` *(Public)*
Returns all distinct book categories (`List<string>`).

#### `GET /api/books/{bookId}` *(Public — Used by BillingService)*
Get full details for a single book by `bookId`. Returns **200 OK** (`BookResponseDto`) or **404 Not Found**.

#### `POST /api/books` *(Requires JWT)*
Create a new book (`BookRequestDto`). Returns **201 Created** or **400 Bad Request**.

#### `PUT /api/books/{bookId}` *(Requires JWT)*
Update an existing book with `BookRequestDto`. Returns **200 OK**, **400 Bad Request**, or **404 Not Found**.

#### `DELETE /api/books/{bookId}` *(Requires JWT)*
Delete a book by `bookId`. Returns **200 OK** or **404 Not Found**.

---

### B. Inventory / Stock Management (`api/books`) — *For BillingService*

#### `PATCH /api/books/{bookId}/stock` *(Requires JWT)*
Adjust stock for a single book (`{ "quantityChange": -2 }`). Prevents negative stock (`400 Bad Request`).

#### `POST /api/books/reserve-stock` *(Requires JWT)*
Atomically deduct stock for multiple books in one transaction. Validates all items before saving; rolls back if any book is missing or has insufficient stock.

#### `POST /api/books/restore-stock` *(Requires JWT)*
Atomically restore stock for multiple books using the same request body (`{ "items": [{ "bookId": 1, "quantity": 2 }] }`).

---

### C. Wishlist (`api/books/wishlist` — Requires JWT)
- `GET /api/books/wishlist` — List saved wishlist books for the logged-in user
- `POST /api/books/wishlist/{bookId}` — Add a book to wishlist (`201 Created`, `400` if duplicate, `404` if book not found)
- `DELETE /api/books/wishlist/{bookId}` — Remove a book from wishlist (`200 OK`, `404` if not in wishlist)

---

### D. Book Reviews (`api/books/{bookId}/reviews`)
- `GET /api/books/{bookId}/reviews` *(Public)* — List all reviews for a book
- `POST /api/books/{bookId}/reviews` *(Requires JWT)* — Add or update the logged-in user's review (`{ "rating": 5, "comment": "Great book!" }`, rating `1..5`) and recalculate `averageRating` / `ratingCount`
- `DELETE /api/books/{bookId}/reviews` *(Requires JWT)* — Delete the logged-in user's review and recalculate ratings
