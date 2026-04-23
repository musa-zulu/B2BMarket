# Solution Design & Trade-offs

## Architecture Overview

The solution follows **Clean Architecture** with strict inward dependency flow:

```
Domain  ←  Application  ←  Infrastructure
                ↑
               API
```

No outer layer has any knowledge of layers further inward. The Domain has zero dependencies on any framework or NuGet package.

---

## Layer Responsibilities

### Domain
Pure C# entities and interfaces. All business rules live here:
- `Product.DeductQuantity()` enforces stock rules and throws `InsufficientStockException`
- `Order.Create()` enforces the "at least one item" invariant
- Domain exceptions map 1:1 to HTTP status codes at the API boundary

### Application
Orchestrates use cases via **CQRS with MediatR**:
- Commands mutate state (`CreateProduct`, `SubmitOrder`)
- Queries read state (`GetProductById`, `BrowseProducts`, `GetOrderById`, `GetMyOrders`, `GenerateToken`)
- **FluentValidation** validators run as a MediatR pipeline behaviour before any handler is reached
- A `LoggingBehavior` wraps every request for structured tracing
- `ICacheService` is injected into read handlers to serve cached results before hitting the database

### Infrastructure
All I/O concerns:
- **EF Core 9** with SQL Server — Fluent configurations in separate `IEntityTypeConfiguration<T>` classes
- `MemoryCacheService` wraps `IMemoryCache` with prefix-based invalidation and key tracking
- `JwtTokenGenerator` issues HS256 tokens for local development
- `UnitOfWork` wraps `AppDbContext.SaveChangesAsync`

### API
**Minimal API endpoints** registered via `IEndpoint` / `AddEndpoints` pattern
 template:
- Each endpoint is a self-contained class implementing `IEndpoint`
- `EndpointHandlerInvoker` exposes handler delegates for direct unit testing without spinning up a web host
- `BearerSecuritySchemeTransformer` registers the JWT scheme with the built-in OpenAPI document
- `ExceptionHandlingMiddleware` is a safety net for any exceptions that escape endpoints
- Auth failures return structured `ProblemDetails` via `OnChallenge` and `OnForbidden` JWT events

---

## Data Model

```
Products
  Id            GUID PK
  Name          NVARCHAR(200)
  Sku           NVARCHAR(100) UNIQUE
  UnitPrice     DECIMAL(18,4)
  AvailableQuantity INT
  Category      NVARCHAR(100) nullable
  RowVersion    ROWVERSION (concurrency token)

Orders
  Id            GUID PK
  CustomerRef   NVARCHAR(256)
  CreatedAt     DATETIME2

OrderItems
  Id                   GUID PK
  OrderId              GUID FK → Orders
  ProductId            GUID FK → Products (no EF nav — intentional)
  Quantity             INT
  UnitPriceAtPurchase  DECIMAL(18,4)
```

`UnitPriceAtPurchase` is a **price snapshot** — immune to future product price changes. This is a deliberate denormalisation that models the real-world requirement that historical order totals must never change.

---

## Catalog Browsing at Scale

`GET /api/v1/products` supports:

| Feature | Implementation |
|---|---|
| Full-text search | `EF.Functions.Like` on `Name` |
| Category filter | Exact match, backed by `IX_Products_Category_Name` |
| Sorting | `name`, `price`, `quantity` — server-side `OrderBy` |
| Pagination | Offset-based with configurable `page` / `pageSize` (max 100) |
| Caching | Results cached for 2 minutes keyed by serialised query parameters |

**Indexes added:**
- `IX_Products_Sku` (unique) — enforces SKU uniqueness at DB level
- `IX_Products_Category_Name` (composite) — covers the most common browse pattern
- `IX_Products_UnitPrice` — supports price sort/filter

**Caching strategy:**
- Browse results are cached for 2 minutes per unique query combination
- Any write to `Products` (create) or `Orders` (submit, which deducts stock) invalidates all browse cache entries via prefix removal
- Individual product reads are cached for 5 minutes and invalidated on stock changes

**Pagination trade-off:** Offset pagination was chosen for simplicity and Swagger explorability. At very large offsets (e.g. page 5,000) it degrades because SQL Server must count and skip all preceding rows. The production upgrade path is **keyset (cursor) pagination** encoding the last-seen `(Name, Id)` as an opaque continuation token.

---

## Concurrency on Stock Deduction

Two customers simultaneously buying the last unit is handled via **Optimistic Concurrency with Retry**:

1. `Product` has a SQL Server `ROWVERSION` column configured as `IsConcurrencyToken()`
2. EF Core includes the token in `UPDATE … WHERE RowVersion = @original`
3. If another transaction committed first, EF raises `DbUpdateConcurrencyException`
4. `SubmitOrderCommandHandler` catches it, reloads the affected entities, and retries up to **3 times**
5. After 3 failures the request surfaces a 500 — the caller can retry at the HTTP level

**Why not pessimistic locking?**
`SELECT … WITH (UPDLOCK, ROWLOCK)` serialises all concurrent buyers of the same product, reducing throughput and risking deadlocks under high concurrency. Optimistic concurrency performs better when conflicts are infrequent (the common case).

---

## Authentication & Authorization

**Chosen approach:** HS256 shared-secret tokens for local development.

**Why not Auth0 RS256?**
Auth0 requires a tenant, network access, and JWKS endpoint. The HS256 approach delivers identical code paths and security semantics locally. The migration path to RS256 is a one-line swap of `IssuerSigningKey` for `IssuerSigningKeyResolver` pointing at the Auth0 JWKS URI.

**Role mapping:**

| JWT `role` claim | Policies satisfied | Permitted endpoints |
|---|---|---|
| `admin` | `AdminOnly`, `Authenticated` | `POST /products`, `GET /orders/{id}` (any order) |
| `customer` | `CustomerOnly`, `Authenticated` | `POST /orders`, `GET /orders/{id}` (own only), `GET /orders/my` |
| either | `Authenticated` | `GET /products`, `GET /products/{id}` |

`MapInboundClaims = false` is set on `AddJwtBearer` to prevent ASP.NET's default behaviour of remapping the `role` claim to the long Microsoft URI claim type, which would silently break `RequireRole("admin")`.

Order ownership is enforced in `GetOrderByIdQueryHandler` — inside the Application layer — rather than in the endpoint. This makes the rule testable without an HTTP context.

---

## Caching Design

| Cache key | TTL | Invalidated by |
|---|---|---|
| `product:{id}` | 5 min | `SubmitOrder` (stock deducted) |
| `products:browse:{query-hash}` | 2 min | `CreateProduct`, `SubmitOrder` |

`ICacheService` is an interface in the Application layer — the Infrastructure `MemoryCacheService` implementation is injected. This keeps the Application layer testable with a substituted no-op cache in unit tests.

For production, replacing `MemoryCacheService` with a `RedisCacheService` implementation requires no changes to any handler — only a registration change in `DependencyInjection.cs`.

---

## Error Handling Strategy

Two layers:

1. **Endpoint try/catch** — each endpoint handles its own domain exceptions and returns typed `ProblemDetails`. This makes the error contract explicit in the OpenAPI schema via `.Produces<ProblemDetails>(status)`.
2. **`ExceptionHandlingMiddleware`** — catches anything that escapes the endpoint (infrastructure exceptions, unexpected nulls) and returns a generic 500.
3. **JWT events** — `OnChallenge` and `OnForbidden` return `ProblemDetails` for 401/403 so auth failures have the same response shape as domain errors.

---

## Testing Strategy

| Test type | Project | Tool | Purpose |
|---|---|---|---|
| Domain unit | UnitTests | xUnit + FluentAssertions | Entity invariants, no mocks needed |
| Application unit | UnitTests | xUnit + NSubstitute | Handler logic isolated from I/O |
| Validator unit | UnitTests | FluentValidation.TestHelper | Validation rule coverage |
| Cache unit | UnitTests | Real `IMemoryCache` | Cache hit/miss/expiry/prefix removal |
| Endpoint unit | UnitTests | NSubstitute + `EndpointHandlerInvoker` | Handler delegate logic without HTTP |
| Integration | IntegrationTests | `WebApplicationFactory` + EF InMemory | Full HTTP stack, auth, routing, serialisation |
| Cache integration | IntegrationTests | `WebApplicationFactory` | Invalidation after writes |

NSubstitute was chosen over Moq for its cleaner argument matching syntax and better support for async return values in .NET 10.

---

## Trade-offs Made Within the Time-box

| Decision | Chosen | Production alternative |
|---|---|---|
| Schema management | `EnsureCreatedAsync` | EF Core migrations + CI pipeline |
| Authentication | HS256 shared secret | Auth0 RS256 + JWKS |
| Search | `LIKE` | SQL Server Full-Text Search or Elasticsearch |
| Pagination | Offset | Keyset / cursor pagination |
| Caching backend | `IMemoryCache` (in-process) | Redis (distributed, survives restarts) |
| Integration test DB | EF InMemory | Testcontainers with real SQL Server |
| Cache integration test | Asserts on HTTP responses | Assert on `ICacheService` call counts |
| Concurrency test | Unit test only | Load test with k6 or NBomber |
| Rate limiting | None | ASP.NET `RateLimiterMiddleware` |
| Logging | `ILogger` console | Structured logging with Serilog + Seq |
| Health checks | None | `AddHealthChecks()` with DB + cache probes |

---