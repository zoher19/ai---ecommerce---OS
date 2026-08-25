# AI Commerce OS — Backend

A full-featured e-commerce backend for a luxury perfume store, built with ASP.NET Core Web API. This is the first of three portfolio projects designed to demonstrate production-grade backend architecture: correct handling of concurrency, historical data integrity, and a clean separation of concerns across layers.

> **Frontend:** Built separately in Angular — see [ai-commerce-os-frontend](#) *(link when published)*

---

## Why this project exists

Most portfolio e-commerce projects are simple CRUD apps. This one focuses on the problems that actually separate junior from mid-level backend engineers:

- **Concurrency-safe inventory** — preventing two customers from buying the last unit of stock at the same time
- **Historical accuracy** — an order's invoice is a frozen snapshot at purchase time; it never changes even if the product's price or name changes later
- **Soft delete over hard delete** — products can be deactivated without breaking foreign keys on past orders
- **Strict layered architecture** — the API layer cannot bypass the business layer to talk to the database directly, enforced at the project-reference level, not just by convention

---

## Tech Stack

- **ASP.NET Core Web API** (.NET 8)
- **Entity Framework Core** (Database-First)
- **SQL Server**
- **ASP.NET Core Identity** (`PasswordHasher`) for secure password hashing
- **Swagger / OpenAPI** for API documentation

---

## Architecture

The solution follows a strict N-layer architecture as separate projects, not just folders — each layer can only reference the layer directly beneath it:

```
PerfumeStore.Api          → Controllers, routing, request/response handling
        ↓ references
BusinessLayerPerfume       → Services, DTOs, business rules, validation
        ↓ references
DataLayerPerfume            → EF Core entities, DbContext, database mapping
```

The API layer has **no reference** to the Data layer — it can only reach the database through the Business layer. This is enforced by project references, so it can't be bypassed by mistake.

---

## Database Design

10 tables, designed around a few core principles:

| Principle | Where it's applied |
|---|---|
| **Snapshot / Historical Accuracy** | `OrderItem` stores the product's name and price *at the time of purchase*, independent of the live `Product`/`ProductVariant` data |
| **Soft Delete** | `Product` and `ProductVariant` use an `IsActive` flag instead of being deleted, so past orders always keep a valid foreign key |
| **JSON only for flexible, non-critical data** | `ProductVariant.AttributesJson` stores size/concentration as JSON — but `Price` and `StockQuantity` are real typed columns, since they're queried, filtered, and calculated on |
| **Separate audit trail for payments** | `Payment` is its own table (not a status column on `Order`), preserving every attempt — including failed ones — for future fraud analysis |

<details>
<summary>Full schema (click to expand)</summary>

- **Category** — flat, no subcategories
- **Product** — belongs to a Category, soft-deletable
- **ProductImage** — multiple images per product, one marked as main
- **ProductVariant** — the actual purchasable unit (size/concentration), holds price & stock
- **User** — Admin/Customer roles, hashed passwords
- **Cart** — 1:1 with User (enforced via unique constraint)
- **CartItem** — composite unique constraint on (CartId, ProductVariantId): adding the same item twice updates quantity instead of duplicating rows
- **Order** — one user, many orders
- **OrderItem** — frozen snapshot of what was purchased
- **Payment** — one or more payment attempts per order

</details>

---

## Key Features

### 🛒 Full Checkout Flow
Converts a cart into an order in a single operation: validates stock availability, snapshots pricing and product descriptions, deducts inventory, creates a payment record, and clears the cart — all in one transaction.

### 🔐 Authentication
Password hashing via `PasswordHasher<User>` (never stores or logs plain-text passwords), with separate, deliberately-scoped endpoints for registration, login, profile updates, and password changes (the latter requires re-verifying the current password).

### 📦 Product Management
Full CRUD for products, with nested management of images and variants — including automatic handling of the "only one main image" rule.

### 🧠 DTO-Driven API
Every endpoint returns purpose-built DTOs, never raw EF Core entities — preventing circular references in JSON serialization and ensuring sensitive fields (like password hashes) never leave the server.

---

## API Overview

```
Category:  GET/POST/PUT/DELETE /api/Category
Product:   GET/POST/PUT/DELETE /api/Product (+ image/variant sub-endpoints)
Cart:      GET /api/Cart, POST/PUT/DELETE /api/Cart/items
Order:     GET /api/Order, POST /api/Order/checkout
User:      POST /api/User/register, /login, PUT .../profile, .../change-password
```

Full interactive documentation available via Swagger UI when running locally (`/swagger`).

---

## Running Locally

1. Clone the repository
2. Update the connection string in `appsettings.json` to point to your local SQL Server instance
3. Run the SQL scripts (or restore from the provided schema) to create the database
4. `dotnet run` from `PerfumeStore.Api`, or run via Visual Studio

---

## Roadmap

- [ ] JWT-based authentication for stateless, role-protected endpoints
- [ ] Unit tests for critical business logic (inventory concurrency, cart merging, checkout)
- [ ] AI-powered semantic product search
- [ ] AI-generated product descriptions

---

## About this project

Built as the first of three portfolio projects, each targeting a different core backend engineering skill: this one focuses on data integrity and concurrency in a commerce domain. The other two (in progress) cover subscription billing/idempotency and incident-management systems.
