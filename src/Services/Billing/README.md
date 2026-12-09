# Billing Microservice

Clean Architecture microservice (`API`, `Application`, `Domain`, `Infrastructure`) for Shopping Cart, Checkout/Orders, and Payments.

- **Port:** `http://localhost:5272` (configured in `BookStore.ApiGateway/ocelot.json` at `/api/billing/...`)
- **Database:** PostgreSQL (`BookStoreBillingDb`)
- **Inter-Service Integration:**
  - `User Service` (`http://localhost:5268`): Validates delivery address (`GET /api/user/addresses/{addressId}`) with JWT forwarding
  - `Books Service` (`http://localhost:5270`): Verifies books & prices (`GET /api/books/{bookId}`), reserves stock (`POST /api/books/reserve-stock`), and restores stock (`POST /api/books/restore-stock`) on failure or cancellation
