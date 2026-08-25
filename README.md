# MOOD — AI Commerce OS

A full-stack e-commerce platform for a luxury perfume store — ASP.NET Core Web API backend, Angular frontend, and an AI-powered product description generator. Built as a portfolio project focused on production-grade backend architecture: correct handling of concurrency, historical data integrity, and clean separation of concerns.

---

## 📸 Screenshots

<!-- 
HOW TO ADD YOUR PHOTOS:
1. Create a folder at the root of this repo called "screenshots"
2. Put your screenshot images there (e.g. homepage.png, shop.png, product-details.png, cart.png, checkout.png, admin-dashboard.png)
3. Replace the placeholder lines below with the real filenames, keeping this exact format:
   ![Description](screenshots/filename.png)
-->

| Homepage | Shop |
|---|---|
| ![Homepage](screenshots/homepage.png) | ![Shop](screenshots/shop.png) |

| Product Details | Cart |
|---|---|
| ![Product Details](screenshots/product.png) | ![Cart](screenshots/cart.png) |

| Admin Dashboard | Product Management |
|---|---|
| ![Admin Dashboard](screenshots/dashboard.png) | ![Admin Products](screenshots/addproduct.png) |

| before ai description | after ai description |
|---|---|
| ![Admin Dashboard](screenshots/addproduct.png) | ![Admin Products](screenshots/addproductwithai.png) |

---

## Why this project exists

Most portfolio e-commerce projects are simple CRUD apps. This one focuses on the problems that actually separate junior from mid-level engineers:

- **Concurrency-safe inventory** — preventing overselling when stock runs low
- **Historical accuracy** — an order's invoice is a frozen snapshot at purchase time; it never changes even if the product's price or name changes later
- **Soft delete over hard delete** — products can be deactivated without breaking foreign keys on past orders
- **Strict layered backend architecture** — the API layer cannot bypass business logic to talk to the database directly, enforced at the project-reference level
- **Real AI integration** — not a chatbot bolted on for show, but a targeted feature (AI-generated product descriptions) that solves an actual problem small store owners have

---

## Tech Stack

**Backend**
- ASP.NET Core Web API (.NET 8)
- Entity Framework Core (Database-First)
- SQL Server
- ASP.NET Core Identity (`PasswordHasher`) for secure password hashing
- Google Gemini API for AI-generated product descriptions
- Swagger / OpenAPI

**Frontend**
- Angular (standalone components, Signals, Reactive Forms)
- RxJS
- Custom SCSS design system (no UI framework)

---

## Architecture

### Backend — Strict N-Layer

```
PerfumeStore.Api          → Controllers, routing, request/response handling
        ↓ references
BusinessLayerPerfume       → Services, DTOs, business rules, validation
        ↓ references
DataLayerPerfume            → EF Core entities, DbContext, database mapping
```

The API layer has **no reference** to the Data layer — it can only reach the database through the Business layer. This is enforced by project references, not just convention.

### Frontend — Feature-Based Angular Structure

```
src/app/
├── core/
│   ├── models/      → TypeScript interfaces matching backend DTOs exactly
│   ├── services/     → ApiService (single source of truth for all HTTP calls), AuthService
│   └── guards/        → AdminGuard for role-based route protection
└── pages/            → Login, Register, Home, Shop, Product Details, Cart, Checkout, Account, Admin/*
```

---

## Key Features

### 🛒 Full Checkout Flow
Converts a cart into an order in a single atomic operation: validates stock availability, snapshots pricing and product descriptions at purchase time, deducts inventory, creates a payment record, and clears the cart.

### 🔐 Authentication & Account Management
Password hashing via `PasswordHasher<User>` (never stores plain-text passwords), with dedicated endpoints for registration, login, profile updates, and password changes — the latter requiring re-verification of the current password.

### 🧠 AI-Generated Product Descriptions
Admins can type a few rough notes (e.g. "woody, warm, evening") into a product's description field and generate a polished, brand-appropriate description via Google Gemini — a genuine time-saver for store owners who aren't copywriters.

### 📊 Admin Dashboard
Real-time stats (today's sales, new orders, low stock alerts, monthly revenue), a 14-day sales trend chart, and full management screens for products, inventory, and orders — including toggleable activate/deactivate state for products and variants.

### 📦 Smart Inventory Handling
Products with zero stock across all variants are automatically hidden from the public storefront, while remaining fully visible and manageable in the admin panel.

---

## Database Design

10 tables, designed around a few core principles:

| Principle | Where it's applied |
|---|---|
| **Snapshot / Historical Accuracy** | `OrderItem` stores the product's name and price *at the time of purchase*, independent of the live `Product`/`ProductVariant` data |
| **Soft Delete** | `Product` and `ProductVariant` use an `IsActive` flag instead of being deleted, so past orders always keep a valid foreign key |
| **JSON only for flexible, non-critical data** | `ProductVariant.AttributesJson` stores size/concentration as JSON — but `Price` and `StockQuantity` are real typed columns, since they're queried, filtered, and calculated on |
| **Separate audit trail for payments** | `Payment` is its own table (not a status column on `Order`), preserving every attempt — including failed ones |

---

## Running Locally

### Backend
1. `cd PerfumeStore.Api`
2. Update the connection string in `appsettings.json` (or User Secrets) to point to your local SQL Server instance
3. Add your Gemini API key to User Secrets: `dotnet user-secrets set "Gemini:ApiKey" "your-key-here"`
4. Run the SQL scripts to create the database schema
5. `dotnet run`, or run via Visual Studio — API available at `https://localhost:7048`, Swagger at `/swagger`

### Frontend
1. `cd Perfume-Store-frontend`
2. `npm install`
3. `ng serve` — available at `http://localhost:4200`

Both need to be running simultaneously for the app to work end-to-end.

---

## Roadmap

- [ ] JWT-based authentication for stateless, role-protected endpoints
- [ ] Unit tests for critical business logic (inventory concurrency, cart merging, checkout)
- [ ] Password reset flow (email-based)
- [ ] AI-powered semantic product search

---

## About this project

Built as the first of three portfolio projects, each targeting a different core backend engineering skill: this one focuses on data integrity, concurrency, and full-stack integration in a commerce domain. The other two (in progress) cover subscription billing/idempotency and incident-management systems.
