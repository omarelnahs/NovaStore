# NovaStore

A full-stack e-commerce platform built as a modular monolith. This README is the project handoff for developers and AI coding agents. It describes the intended business scope, known implementation state, architectural conventions, and safe workflow for continuing development. The repository is the source of truth: inspect the current files before making changes. Planned features below are not claims of implementation.

## 1. Project goals

Build a complete e-commerce application with a maintainable .NET backend and a Next.js frontend. Start with the business model and UI requirements, then implement features incrementally with working API endpoints and tests.

### Business requirements

- Product catalog with categories, products, product variants, options (e.g. size and color), and product images.
- Track product availability and handle out-of-stock variants.
- Shopping cart and checkout, including guest checkout.
- Shipping with a configurable free-shipping threshold.
- Cash on delivery (COD) and online payment; online payment integration may remain a skeleton until a provider is chosen.
- Orders and cancellation after confirmation; define exact allowed state transitions before implementing.
- Keep payment, email, image storage, and shipping providers behind replaceable abstractions. Do not assume a real provider is integrated.

Exact pricing, stock reservation, cancellation, payment, shipping, and fulfillment rules still need to be specified before implementing those workflows. Do not invent business rules silently.

## 2. Technology stack

- Backend: C#, .NET 10, ASP.NET Core Web API.
- Persistence: SQL Server, EF Core 10, migrations, LocalDB for local development.
- Frontend (planned): Next.js, React, TypeScript.
- Architecture: modular monolith; layered Domain, Application, Infrastructure and API host.
- Patterns: repository interfaces, EF Core repositories, Unit of Work, command/query handlers, dependency injection.
- API testing: Postman; automated test projects are planned.

The last reported SDK was 10.0.404. Verify installed SDKs and package versions from the repository before changing dependencies.

## 3. Solution structure

```text
NovaStore.slnx
src/
  BuildingBlocks/
    NovaStore.BuildingBlocks/
  Modules/
    Catalog/
      NovaStore.Modules.Catalog.Domain/
      NovaStore.Modules.Catalog.Application/
      NovaStore.Modules.Catalog.Infrastructure/
    Inventory/
      NovaStore.Modules.Inventory.Domain/
      NovaStore.Modules.Inventory.Application/
      NovaStore.Modules.Inventory.Infrastructure/
    Identity/
      NovaStore.Modules.Identity.Domain/
      NovaStore.Modules.Identity.Application/
      NovaStore.Modules.Identity.Infrastructure/
  NovaStore.Api/
tests/
  Modules/
    Catalog/
      NovaStore.Modules.Catalog.UnitTests/
    Inventory/
      NovaStore.Modules.Inventory.UnitTests/
    Identity/
      NovaStore.Modules.Identity.UnitTests/
```

Paths above are a logical overview; inspect the current tree for exact names. `project.tree.txt`, if present, is a historical snapshot and may be stale. Do not treat generated `bin/` or `obj/` files as source.

### Layer responsibilities

- **Domain:** entities, enums, aggregate behavior, invariants; no EF Core or HTTP dependencies.
- **Application:** DTOs, requests, commands, queries, handlers, repository interfaces, Unit of Work interface, application exceptions, and DI registration.
- **Infrastructure:** EF Core DbContext, entity configurations, repositories, migrations and persistence DI.
- **API:** controllers, HTTP routing, middleware and composition root. Keep business rules in the domain/application, not controllers.

Application depends on Domain. Infrastructure depends on Application and Domain. API composes Application and Infrastructure. Avoid cross-module database access; design explicit contracts when additional modules are introduced.

## 4. Current implementation status

This is the last known state from the development walkthrough, not a live repository audit. Verify it against the current code and migrations.

### Catalog: implemented and manually tested

- Category entity, configuration, repository and application handlers (reorganized under `Features/Categories/Commands` and `Queries`).
- Category create, list, get by ID/slug, update, change status and delete endpoints.
- Category handlers validate parent category existence, prevent circular parent hierarchies, and throw `ValidationException` / `NotFoundException` / `ConflictException` consistently.
- Product entity and basic create, list, get by ID/slug, update and archive use cases.
- Product repository, application DTOs/requests, handlers and API controller.
- Product variant, option and image domain entities, EF configurations, application workflows and API controllers are implemented (`GET /api/products/{id}` and `GET /api/products/slug/{slug}` return `ProductDetailsDto` with variants, options and images).
- Product lifecycle endpoints (`activate`, `draft`, `archive`) allow free status transitions; activation requires at least one active variant.
- `ProductStatus` moved to `Domain/Enums/`; `DomainException` added for domain rule violations.
- CatalogDbContext, EF configurations and migrations exist (`InitialCatalog`, `AddProductImageSortOrderConstraint`, `AddVariantPriceAndPrimaryImageConstraints`; apply pending migrations locally via `dotnet ef database update`).
- Global exception middleware in the API handles `ValidationException`, `ArgumentException`, `NotFoundException`, `ConflictException`, `DomainException`, client cancellation (`499`), and SQL unique index violations (`2601`/`2627` -> `409`), logging 4xx as warnings and 5xx as errors.
- Template leftovers (`WeatherForecast`) removed and Git initialized with `.gitignore`.
- `GET /api/categories` and `GET /api/products` support pagination, filtering, search, and sorting and return `PagedResult<T>`.
- Shared building blocks extracted to `src/BuildingBlocks/NovaStore.BuildingBlocks` (`DomainException`, `ValidationException`, `NotFoundException`, `ConflictException`, `UnauthorizedException`, `ForbiddenException`, `PagedResult<T>`, `IUnitOfWork`, `RoleNames`, `ICurrentUser`), with module-specific unit-of-work marker interfaces (`ICatalogUnitOfWork`, `IInventoryUnitOfWork`, `IIdentityUnitOfWork`).
- `ExceptionHandlingMiddleware` also maps `DbUpdateConcurrencyException` to `409 Conflict`.
- Unit test project created at `tests/Modules/Catalog/NovaStore.Modules.Catalog.UnitTests` and added to `NovaStore.slnx` (xUnit + in-memory fakes for Domain & Application handlers). Verified: **44 passed, 0 failed, 0 skipped**.

### Inventory: implemented

- Separate `inventory` SQL schema inside `NovaStoreDb` with `InventoryDbContext` and history table `inventory.__EFMigrationsHistory` (`InitialInventory` migration generated; apply locally with `dotnet ef database update --context InventoryDbContext`).
- Reservation model: `QuantityOnHand`, `QuantityReserved`, computed `AvailableQuantity = QuantityOnHand - QuantityReserved`, optimistic concurrency via `RowVersion`, `StockReservation` lifecycle (`Active -> Committed | Released | Expired`), and `StockMovement` audit trail.
- Strict out-of-stock enforcement: reservations exceeding `AvailableQuantity` are rejected with `DomainException` (`409 Conflict`). Stale reservations are auto-expired during new reservation attempts and can also be swept via endpoint.
- Cross-module variant existence check goes through `IVariantExistenceChecker` (`CatalogVariantExistenceChecker` in API host) with no direct cross-module database access.
- Unit test project `tests/Modules/Inventory/NovaStore.Modules.Inventory.UnitTests` added to `NovaStore.slnx`. Verified: **16 passed, 0 failed, 0 skipped**.

### Identity: implemented

- Separate `identity` SQL schema inside `NovaStoreDb` with `IdentityDbContext` and history table `identity.__EFMigrationsHistory` (`InitialIdentity` migration generated; apply locally with `dotnet ef database update --context IdentityDbContext`).
- Two roles: `Customer` (`0`) and `Admin` (`1`). Catalog `GET` endpoints are public; Catalog mutations (`POST`/`PUT`/`PATCH`/`DELETE`), `InventoryController`, and `UsersController` require `Admin`. `ICurrentUser` supports optional authentication for future Guest Checkout.
- PBKDF2-SHA512 password hashing (`Pbkdf2PasswordHasher`) + short-lived JWT Access Tokens (`Microsoft.IdentityModel.JsonWebTokens`) + DB-backed revocable/rotatable SHA-256-hashed Refresh Tokens.
- Custom `JwtAuthenticationHandler` wired in `NovaStore.Api` returning unified `401`/`403` JSON responses.
- Development-only Admin seeder (`IdentityDataSeeder`, configured via `AdminSeed` in `appsettings.Development.json`; skips gracefully if Identity migrations are not applied yet).
- Default dev Admin credentials (change in production!): `admin@novastore.local` / `Admin123!ChangeMe`.
- Unit test project `tests/Modules/Identity/NovaStore.Modules.Identity.UnitTests` added to `NovaStore.slnx`. Verified: **18 passed, 0 failed, 0 skipped**.

### Verified manually in Postman

- Product create, get by ID, get by slug, list, update, archive, and archive verification.
- Product create with missing category -> 404.
- Duplicate product slug -> 409.
- Product update with missing category -> 404.
- Empty category ID -> 400.
- Unexpected exception fallback is implemented as 500 with a generic message and logging; not yet verified by a dedicated test.

### Next work

1. Inspect current ProductVariant and ProductVariantOption entities and EF configurations.
2. Design variant DTOs and request validation; implement repository/application workflows and API endpoints incrementally.
3. Implement product image workflows and primary-image rules.
4. Review error handling across category and product handlers, including database constraint races and model validation responses.
5. Add automated unit and integration tests; review migrations against the current model.
6. Plan cart, checkout, inventory, orders, shipping and payment modules; then implement the frontend and remaining integrations.

Do not assume other modules or frontend features already exist.

## 5. Catalog domain and rules

### Category

- ID is a GUID; name, slug, optional description, optional parent category ID, active status.
- Slugs are trimmed and lowercased; category slug is unique.
- Parent relationship is self-referencing; deletion must respect products and child categories. Inspect current handlers for exact behavior.

### Product

- ID, CategoryId, Name, Slug, Description, Status, CreatedAtUtc, UpdatedAtUtc.
- Product is the aggregate root for variants and images.
- Status enum: Draft = 0, Active = 1, Archived = 2.
- New products start as Draft. Status can transition freely between Draft, Active, and Archived, and editing is allowed in any status. Activation requires at least one active variant. Archiving changes status rather than deleting the row.
- Name max 200, slug max 220, description max 4000. Slug is trimmed and lowercased.
- Product slug is globally unique. Create/update handlers check category existence and slug uniqueness; update excludes the current product ID.
- Basic product creation does not yet create variants or images.

### ProductVariant / ProductVariantOption

- Variant has SKU, price, optional compare-at price, active status and options.
- SKU is normalized to uppercase, max 80, and has a global unique database index.
- Option name max 80, value max 100; option name must be unique within a variant.
- Product.AddVariant checks duplicate SKU within the aggregate. Global SKU uniqueness also requires application checks and the database constraint.
- `CompareAtPrice`, when provided, must be strictly greater than `Price` (enforced in both domain and database check constraint `CK_ProductVariants_CompareAtPrice`).
- Deactivating or removing the last active variant of an `Active` product is blocked with `DomainException` (`409 Conflict`).
- Variant status transitions are controlled through the `Product` aggregate root.

### ProductImage

- Image URL max 2048, nonnegative sort order, primary flag.
- Adding or updating a primary image clears existing primary flags. Enforced at the database level by the filtered unique index `UX_ProductImages_ProductId_Primary` (`[IsPrimary] = 1`), with primary-image swaps executed inside a transaction using a two-step save.
- Storage provider is not finalized; avoid hardcoding a cloud vendor.

## 6. Persistence and conventions

- SQL Server database: `NovaStoreDb`; connection string key: `CatalogDatabase`.
- Example local connection string (do not commit secrets):

```json
{
  "ConnectionStrings": {
    "CatalogDatabase": "Server=(localdb)\\MSSQLLocalDB;Database=NovaStoreDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

- CatalogDbContext implements `IUnitOfWork`; save through `SaveChangesAsync(cancellationToken)`.
- Repositories are registered with scoped lifetime. Register application handlers in Application `DependencyInjection.cs` and repositories in Infrastructure `DependencyInjection.cs`.
- Tracked entities loaded for mutation are saved by EF Core change tracking; no redundant repository Update method is required.
- Read-only list queries use `AsNoTracking()`. Aggregate reads include variants/options and images where needed, using split queries.
- EF configuration uses `IEntityTypeConfiguration<T>` and assembly scanning. Review generated migrations before applying schema changes. Do not delete or rewrite applied migrations casually.
- SQL Server unique constraints remain necessary even with application prechecks; handle concurrent conflicts deliberately.
- Pass cancellation tokens through async operations. Use UTC timestamps.

## 7. API endpoints

Local API previously ran at `http://localhost:5112`; check the actual launch output if the port changes.

| Method | Route | Purpose |
|---|---|---|
| POST | `/api/categories` | Create category |
| GET | `/api/categories` | List categories (`PagedResult<CategoryDto>`; query: `page`, `pageSize` 1–100 default 20, `parentCategoryId`, `rootOnly`, `isActive`, `search`, `sortDirection` `asc`/`desc`) |
| GET | `/api/categories/{id}` | Get category by ID |
| GET | `/api/categories/slug/{slug}` | Get category by slug |
| PUT | `/api/categories/{id}` | Update category |
| PATCH | `/api/categories/{id}/status` | Change category status (`{ "isActive": true }`) |
| DELETE | `/api/categories/{id}` | Delete category |
| POST | `/api/products` | Create product |
| GET | `/api/products` | List products (`PagedResult<ProductDto>`; query: `page`, `pageSize` 1–100 default 20, `categoryId`, `status`, `search`, `sortBy` `name`/`createdAt`/`updatedAt`, `sortDirection` `asc`/`desc`) |
| GET | `/api/products/{id}` | Get product details by ID (with variants & images) |
| GET | `/api/products/slug/{slug}` | Get product details by slug (with variants & images) |
| PUT | `/api/products/{id}` | Update product |
| PATCH | `/api/products/{id}/activate` | Activate product (requires >= 1 active variant) |
| PATCH | `/api/products/{id}/draft` | Move product to Draft |
| PATCH | `/api/products/{id}/archive` | Archive product |
| POST | `/api/products/{productId}/variants` | Add product variant (with optional options) |
| PUT | `/api/products/{productId}/variants/{variantId}` | Update product variant & replace options |
| PATCH | `/api/products/{productId}/variants/{variantId}/status` | Activate/deactivate variant (`{ "isActive": true }`) |
| DELETE | `/api/products/{productId}/variants/{variantId}` | Delete product variant |
| POST | `/api/products/{productId}/images` | Add product image |
| PUT | `/api/products/{productId}/images/{imageId}` | Update product image |
| PATCH | `/api/products/{productId}/images/{imageId}/primary` | Set image as primary |
| DELETE | `/api/products/{productId}/images/{imageId}` | Delete product image |
| GET | `/api/inventory/items` | List stock items (`PagedResult<StockItemDto>`; query: `page`, `pageSize`, `inStockOnly`, `lowStockOnly`) |
| GET | `/api/inventory/items/{productVariantId}` | Get stock item details with reservations & movements |
| POST | `/api/inventory/items` | Initialize stock item for a product variant |
| POST | `/api/inventory/items/{productVariantId}/restock` | Increase stock on hand (`Restock` movement) |
| PUT | `/api/inventory/items/{productVariantId}/adjust` | Adjust stock on hand & optional low-stock threshold (blocked below reserved) |
| POST | `/api/inventory/items/{productVariantId}/restore` | Restore stock (e.g. cancelled order; `OrderRestored` movement) |
| POST | `/api/inventory/reservations` | Reserve stock with TTL (`409` on insufficient stock or duplicate active ref) |
| POST | `/api/inventory/reservations/{reservationId}/commit` | Commit active non-expired reservation (deducts on-hand & reserved) |
| POST | `/api/inventory/reservations/{reservationId}/release` | Release active reservation (restores available quantity) |
| POST | `/api/inventory/reservations/expire-stale` | Sweep and expire all past-due active reservations |
| POST | `/api/auth/register` | Register a new Customer (public; returns access & refresh tokens) |
| POST | `/api/auth/login` | Login with email/password (public; returns access & refresh tokens) |
| POST | `/api/auth/refresh` | Rotate refresh token & issue new access token (public) |
| POST | `/api/auth/logout` | Revoke refresh token (public, idempotent) |
| GET | `/api/auth/me` | Get current authenticated user profile (`[Authorize]`) |
| GET | `/api/users` | List users (`PagedResult<UserDto>`, `Admin` only) |
| GET | `/api/users/{id}` | Get user by ID (`Admin` only) |
| PATCH | `/api/users/{id}/role` | Change user role (`Admin` only; blocks self-role-change) |
| PATCH | `/api/users/{id}/status` | Activate/deactivate user (`Admin` only; deactivating revokes all refresh tokens) |

Verify routes against controller attributes before calling them. Product creation returns 201; update and reads return 200; archive returns 204. Missing resources return 404. Product status currently serializes as an integer unless JSON configuration changes.

Example product creation (replace category ID with one from your database):

```json
{
  "categoryId": "e6b85584-94a3-48d3-bf0e-5646e7824763",
  "name": "Samsung Galaxy S25",
  "slug": "samsung-galaxy-s25",
  "description": "Samsung Galaxy S25 Smartphone"
}
```

Example IDs are local test data, not seed data. Existing slugs cannot be reused, including archived products.

## 8. Error handling

`NovaStore.Api/Middleware/ExceptionHandlingMiddleware.cs` handles exceptions centrally. It is registered in `Program.cs` before authorization and controllers.

| Exception | HTTP status |
|---|---|
| `ValidationException` | 400 |
| `ArgumentException` | 400 |
| `UnauthorizedException` | 401 |
| `ForbiddenException` | 403 |
| `NotFoundException` | 404 |
| `ConflictException` | 409 |
| `DomainException` | 409 |
| `DbUpdateConcurrencyException` | 409 |
| `DbUpdateException` (SQL `2601` / `2627` unique violation) | 409 |
| `OperationCanceledException` (client abort) | 499 |
| Unexpected exception | 500, generic message |

Response shape:

```json
{
  "statusCode": 409,
  "message": "A product with this slug already exists.",
  "traceId": "..."
}
```

Do not expose stack traces or internal exception details in responses. Expected 4xx errors are logged as warnings, client cancellations as information, and 5xx errors as errors. ASP.NET Core automatic model validation can return a different 400 response shape before the handler runs; unify later if desired.

## 9. Local development

Prerequisites: .NET 10 SDK, SQL Server/LocalDB, and a configured connection string. Node.js will be needed when frontend work starts.

From the solution root:

```bash
dotnet --version
dotnet restore NovaStore.slnx
dotnet build NovaStore.slnx
dotnet test tests/Modules/Catalog/NovaStore.Modules.Catalog.UnitTests/NovaStore.Modules.Catalog.UnitTests.csproj
```

Run the API from its project directory, or use the actual project path:

```bash
dotnet run --project src/NovaStore.Api
```

Use the URL printed by the host. OpenAPI is mapped in Development. HTTPS redirection was disabled for local testing; review deployment configuration before production. Never commit credentials or production connection strings.

For migrations, inspect existing migration files and the current model first. Use the Infrastructure project as the migration project and API as startup project; verify exact project paths and EF tooling before running commands. Do not apply destructive migrations without approval.

## 10. Instructions for AI coding agents

1. Read this README, inspect the actual solution tree, and read relevant source files before editing. Repository state overrides this document.
2. Preserve existing architecture, namespaces, naming, and business rules. Do not invent files, endpoints, or requirements as if they already exist.
3. Work incrementally, preferably one coherent feature at a time. Explain planned changes and identify files affected.
4. Keep controllers thin; put use-case logic in handlers and invariants in domain entities. Use DI and existing repository/Unit of Work abstractions.
5. Do not add dependencies, change database schema, or introduce external providers without a clear reason. Ask before destructive actions or ambiguous business decisions.
6. Follow existing cancellation token, async, DTO, validation and exception conventions. Validate at API/application boundaries and enforce invariants in the domain.
7. Build after changes; run relevant tests when available. Report actual commands and results, and explicitly state anything not verified.
8. Never claim tests passed unless executed. Do not fabricate migration status or database contents.
9. Avoid editing generated build outputs, secrets, or unrelated files. Keep changes focused and reviewable.
10. For new endpoints, include happy-path and failure-path tests, expected HTTP status codes, and sample requests. Preserve compatibility unless a breaking change is approved.

## 11. Suggested next task

Review `ProductVariant.cs`, `ProductVariantOption.cs`, their EF configurations, and the current Product aggregate. Propose a minimal variant workflow and API contract consistent with the existing architecture. Identify unresolved business rules before implementing it. Do not assume activation or inventory rules beyond those already in code.

## 12. Maintenance

Update this README as features are implemented. Record verified status separately from planned work. If a tool has no access to the repository or database, request the relevant files or command output rather than guessing.
