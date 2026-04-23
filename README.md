# B2B Marketplace API

A secure, production-grade REST API built with .NET 10, Clean Architecture, CQRS, EF Core, SQL Server, and JWT authentication.

---

## Prerequisites

| Tool | Version |
|---|---|
| .NET SDK | 10.0+ |
| Docker Desktop | Latest |
| Git | Latest |

---

## Quick Start (Recommended — Docker)

```bash
git clone https://github.com/musa-zulu/B2BMarket.git
cd B2B

docker-compose up --build
```

- API: `http://localhost:5000`
- Scalar UI: `http://localhost:5000/scalar/v1`
- SQL Server: `localhost:1433`

The database is created and seeded with 10 products automatically on first run.

---

## Local Development (Without Docker)

**Step 1 - Start SQL Server only**

```bash
docker-compose up sqlserver -d
```

**Step 2 - Run the API**

```bash
cd src/B2B.API
dotnet run
```

- API: `https://localhost:5001`
- Scalar UI: `https://localhost:5001/scalar/v1`

---

## Running Tests

```bash
# All tests
dotnet test

# Unit tests only
dotnet test tests/B2B.UnitTests

# With coverage
dotnet test --collect:"XPlat Code Coverage"
```

---

## Authentication

The API uses HS256 JWT tokens. Use the built-in token generator endpoint — no external identity provider required for local development.

### Generate a Token

```bash
POST http://localhost:5000/api/v1/tokens/generate
Content-Type: application/json

{
  "userId": "user-admin-001",
  "email": "admin@b2b.com",
  "role": "admin"
}
```

```bash
POST http://localhost:5000/api/v1/tokens/generate
Content-Type: application/json

{
  "userId": "user-cust-001",
  "email": "customer@b2b.com",
  "role": "customer"
}
```

Valid roles: `admin`, `customer`

Tokens expire after **60 minutes**.

Copy the returned `token` value and use it in Scalar UI or any HTTP client as:

```
Authorization: Bearer <token>
```

---

## API Endpoints

### Tokens
| Method | Path | Auth | Description |
|---|---|---|---|
| POST | `/api/v1/tokens/generate` | None | Generate a JWT token |

### Products
| Method | Path | Auth | Description |
|---|---|---|---|
| GET | `/api/v1/products` | Any role | Browse catalog with filters, sorting, pagination |
| GET | `/api/v1/products/{id}` | Any role | Get product by ID |
| POST | `/api/v1/products` | Admin only | Create a new product |

### Orders
| Method | Path | Auth | Description |
|---|---|---|---|
| POST | `/api/v1/orders` | Customer only | Submit a new order |
| GET | `/api/v1/orders/{id}` | Any role | Get order by ID (customers: own orders only) |
| GET | `/api/v1/orders/my` | Customer only | Get all orders for the logged-in customer |

---

## Browse Products — Query Parameters

| Parameter | Type | Default | Description |
|---|---|---|---|
| `searchTerm` | string | null | Partial name match |
| `category` | string | null | Exact category filter |
| `sortBy` | string | `name` | `name`, `price`, `quantity` |
| `ascending` | bool | `true` | Sort direction |
| `page` | int | `1` | Page number |
| `pageSize` | int | `20` | Items per page (max 100) |

**Example:**

```
GET /api/v1/products?category=Fasteners&sortBy=price&ascending=false&page=1&pageSize=10
```

---

## Example Workflows

### Admin: Create a Product

```bash
curl -X POST http://localhost:5000/api/v1/products \
  -H "Authorization: Bearer <admin-token>" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Hex Bolt M8",
    "sku": "BOLT-M8",
    "unitPrice": 0.35,
    "availableQuantity": 5000,
    "category": "Fasteners"
  }'
```

### Customer: Submit an Order

```bash
curl -X POST http://localhost:5000/api/v1/orders \
  -H "Authorization: Bearer <customer-token>" \
  -H "Content-Type: application/json" \
  -d '{
    "items": [
      { "productId": "<product-id>", "quantity": 10 }
    ]
  }'
```

### Customer: Get My Orders

```bash
curl http://localhost:5000/api/v1/orders/my \
  -H "Authorization: Bearer <customer-token>"
```

---

## Seed Data

The following products are seeded on first run:

| Name | SKU | Price | Category |
|---|---|---|---|
| Industrial Bolt M10 | BOLT-M10 | $0.45 | Fasteners |
| Industrial Bolt M12 | BOLT-M12 | $0.65 | Fasteners |
| Hex Nut M10 | NUT-M10 | $0.30 | Fasteners |
| Safety Helmet Class A | HELM-CA-01 | $24.99 | Safety |
| Work Gloves L | GLOVE-L | $8.50 | Safety |
| PVC Pipe 50mm x 3m | PIPE-PVC50 | $12.00 | Plumbing |
| Copper Elbow 50mm | ELB-CU50 | $4.75 | Plumbing |
| Electric Motor 1.5kW | MOTOR-15KW | $349.00 | Electrical |
| Cable Trunking 40x25 | TRUNK-4025 | $6.20 | Electrical |
| General Purpose Grease | GREASE-GP | $3.99 | — |

---

## Configuration

All settings are in `src/B2B.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=B2BDb;User Id=sa;Password=P@ssw0rd_123;TrustServerCertificate=True"
  },
  "JwtSettings": {
    "Secret": "dev-super-secret-key-min-32-characters-long!",
    "Issuer": "b2b-api",
    "Audience": "b2b-clients",
    "ExpiryMinutes": 60
  }
}
```

Override any value with environment variables using `__` as separator:

```bash
JwtSettings__Secret=my-new-secret dotnet run
```

---

## Project Structure

```
B2B/
├── src/
│   ├── B2B.Domain/          # Entities, interfaces, domain exceptions
│   ├── B2B.Application/     # CQRS commands/queries, validators, behaviors
│   ├── B2B.Infrastructure/  # EF Core, repositories, JWT, cache
│   └── B2B.API/             # Minimal endpoints, middleware, OpenAPI
└── tests/
    ├── B2B.UnitTests/        # Domain, handler, endpoint, cache tests
    └── B2B.IntegrationTests/ # Full HTTP tests with in-memory DB
```

---

## Error Responses

All errors return RFC 7807 `ProblemDetails`:

```json
{
  "status": 409,
  "title": "Insufficient stock.",
  "detail": "Insufficient stock for product 'Bolt M10'. Requested: 100, Available: 5.",
  "instance": "/api/v1/orders"
}
```

| Scenario | HTTP Status |
|---|---|
| Validation failure | 400 |
| Not found | 404 |
| Duplicate SKU | 409 |
| Insufficient stock | 409 |
| Access denied (order ownership) | 403 |
| Invalid / expired token | 401 |
| Wrong role | 403 |
| Unexpected error | 500 |