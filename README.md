<div align="center">

# 🍽️ SmartDine

### From the first QR scan to the final report — restaurant operations, beautifully connected.

A full-stack restaurant management platform built with **.NET 10**, **Blazor**, and **SQL Server**.
Guests order from their table, the kitchen and waiters work from live dashboards, and the owner
sees every table, order, and rupee in real time.

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Blazor](https://img.shields.io/badge/Blazor-Interactive%20Server-512BD4?style=for-the-badge)
![EF Core](https://img.shields.io/badge/EF%20Core-10.0-512BD4?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL%20Server-SmartDineDb-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![QuestPDF](https://img.shields.io/badge/QuestPDF-Community-F59E0B?style=for-the-badge)
![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen?style=for-the-badge)

[Overview](#overview) · [Features](#features) · [Tech Stack](#tech-stack) · [Architecture](#architecture) · [Getting Started](#getting-started) · [Role Guide](#role-guide) · [Project Structure](#project-structure)

</div>

---

## Overview

**SmartDine** is a complete dine-in restaurant workflow in a single web application. Every counter
(table) has a secure QR code. A guest scans it, registers, and orders from a responsive digital
menu. The order appears instantly on the kitchen display, moves through a strict status workflow,
and is delivered by the waiter. Meanwhile, the owner gets a live view of table occupancy, sales,
and guest behaviour — with printable QR cards and CSV reports built in.

No mobile app, no third-party ordering platform, no manual order slips.

> **Built for real service:** QR entry is token-verified, order lines keep their original dish
> name and price, table sessions roll up spend automatically, and every dashboard is designed for
> the person using it during a busy shift.

### Core concepts

| Concept | Meaning |
| --- | --- |
| **Counter** | A physical table with its own QR code. The app provisions six counters when table QR codes are generated. |
| **Counter session** | One guest stay at a table. Opened when a guest registers or places the first order, closed when the owner marks the table free. |
| **Order lifecycle** | `Placed → Accepted → Preparing → Ready → Delivered` |
| **Waiter call** | An assistance request linked to a guest, order, and table. `Pending → Accepted → Completed` |
| **Guest** | A customer record scoped to a single table visit (name, mobile, party size). |

---

<!--
Screenshots
Add your screenshots to docs/screenshots/ and embed them in this section.
Suggested shots: customer menu, kitchen dashboard, waiter call alert,
owner counter board, reports dashboard, QR management.
-->

## Features

### 📱 Guest experience

- **Scan-to-order** — every table QR opens a token-verified registration page.
- **Quick registration** — name, 10-digit mobile number, and party size.
- **Digital menu** — category filters with counts, live search, dish cards, and a slide-out cart.
- **Responsive checkout** — review the cart, confirm the order, and receive an order number.
- **Live order tracking** — a six-minute preparation countdown and a clean status timeline.
- **Call a waiter** — one tap notifies the waiter, then starts a **three-minute cooldown** with a
  live countdown so requests cannot be spammed.
- **Mobile-first design** — built for the phone that is already in the guest's hand.

### 👨‍🍳 Kitchen display

- **Live order queue** — automatically refreshes every **2 seconds**.
- **Fresh-order highlight** — a newly placed order flashes for **5 seconds** with a "New order"
  banner, without flashing older orders on page load.
- **Strict workflow** — the kitchen can only advance orders to their valid next state:
  `Accept → Start Preparing → Mark Ready`.
- **Kitchen-first cards** — table, guest, order time, item list, and quantity at a glance.
- **Clear columns** — New Order, Preparing, and Completed.

### 🧑‍💼 Waiter dashboard

- **Ready orders** — see every dish that is ready for delivery, with table and guest details.
- **Deliver with one tap** — marking an order delivered updates it everywhere.
- **Customer calls** — acknowledge and complete assistance requests.
- **New-call highlight** — a new request flashes the section and card for **3 seconds**.
- **Live refresh** — polls every **3 seconds** while the page is open.

### 📊 Owner control room

- **Secure owner login** — PBKDF2-SHA256 password hashing with a scoped session.
- **Business overview** — orders today, sales today, active orders, ready orders, available dishes,
  active counters, customers, and recent orders.
- **Counter availability** — live cards for every table showing who is seated, party size, seat
  time, session orders, spend, active waiter calls, and current orders.
- **Mark a table free** — closes the counter session, records its order count and total, and
  releases the table for the next guest.
- **Counter history** — a permanent log of closed sessions with duration, orders, and revenue.
- **Menu management** — add, edit, hide, and delete dishes; ordered dishes are safely hidden
  instead of being erased from history.
- **Order management** — search and filter every order by status.
- **Customer insights** — guest list with visit and spend data.
- **Business intelligence** — revenue KPIs, order trends, peak hours, top dishes, top customers,
  counter performance, and **CSV export** over flexible date ranges.
- **QR management** — generate six secure table QR codes, download individual PNGs, or download a
  print-ready **six-page PDF**.

### 🔐 Platform & engineering

- Tokenized QR entry for every table (64-character cryptographic tokens).
- Server-side order validation against guest, table, and QR token.
- UTC timestamps with IST-aware owner reporting.
- Short-lived `DbContext` instances through `IDbContextFactory`.
- Scoped CSS and reusable Razor components — no separate frontend build.
- Safe, parameterized data access through EF Core.
- Clean service layer: one responsibility per service, one screen per workflow.

---

## Tech Stack

| Layer | Technology |
| --- | --- |
| **Runtime** | .NET 10 |
| **Web framework** | ASP.NET Core + Blazor Web App (Interactive Server render mode) |
| **UI** | Razor components, scoped CSS, responsive layouts, inline SVG icons |
| **Real-time transport** | Blazor Server circuit over SignalR (built in) |
| **Data access** | Entity Framework Core 10 (`Microsoft.EntityFrameworkCore.SqlServer`) |
| **Database** | SQL Server / SQL Server Express (`SmartDineDb`) |
| **QR codes** | QRCoder 1.9 |
| **PDF generation** | QuestPDF 2026.9 (Community license) |
| **Authentication** | PBKDF2-SHA256 (100,000 iterations) + scoped owner session |
| **Tooling** | EF Core CLI, `dotnet` CLI, Visual Studio 2022+ or VS Code |

---

## Architecture

```mermaid
flowchart LR
    subgraph Clients["Client surfaces"]
        C["📱 Customer<br/>QR menu · order tracking"]
        K["👨‍🍳 Kitchen<br/>/kitchen"]
        WA["🧑‍💼 Waiter<br/>/waiter"]
        O["📊 Owner<br/>/owner"]
    end

    subgraph Server["ASP.NET Core 10 · Blazor Web App"]
        UI["Razor components<br/>scoped CSS"]
        SVC["Domain services<br/>orders · kitchen · waiter<br/>counters · reports"]
        EF["EF Core 10<br/>IDbContextFactory"]
        UI --> SVC
        SVC --> EF
    end

    C -->|SignalR circuit| UI
    K -->|SignalR circuit| UI
    WA -->|SignalR circuit| UI
    O -->|SignalR circuit| UI

    EF --> DB[("SQL Server<br/>SmartDineDb")]
    SVC --> FILES["QRCoder · QuestPDF<br/>PNG & PDF QR cards"]
```

### Data model

```mermaid
erDiagram
    CATEGORY ||--o{ MENU_ITEM : groups
    MENU_ITEM o|--o{ ORDER_ITEM : "snapshotted into"
    CUSTOMER ||--o{ RESTAURANT_ORDER : places
    COUNTER ||--o{ RESTAURANT_ORDER : receives
    RESTAURANT_ORDER ||--|{ ORDER_ITEM : contains
    RESTAURANT_ORDER ||--o{ WAITER_CALL : "linked to"
    CUSTOMER ||--o{ WAITER_CALL : raises
    COUNTER ||--o{ WAITER_CALL : "raised at"
    COUNTER ||--o{ COUNTER_SESSION : hosts
    CUSTOMER o|--o{ COUNTER_SESSION : "seated in"
    COUNTER o|--o| CUSTOMER : "currently occupied by"

    CATEGORY {
        int CategoryId PK
        string CategoryName
        bool IsActive
    }
    MENU_ITEM {
        int MenuItemId PK
        int CategoryId FK
        string Name
        decimal Price
        bool IsAvailable
    }
    CUSTOMER {
        int CustomerId PK
        string Name
        string Mobile
        int Guests
    }
    COUNTER {
        int CounterId PK
        string CounterName
        string QrToken
        bool IsOccupied
        int OccupiedByCustomerId FK
    }
    RESTAURANT_ORDER {
        int RestaurantOrderId PK
        string OrderNumber
        int CounterId FK
        int CustomerId FK
        string Status
        decimal TotalAmount
    }
    ORDER_ITEM {
        int OrderItemId PK
        int RestaurantOrderId FK
        int MenuItemId FK
        string ItemName
        int Quantity
        decimal LineTotal
    }
    WAITER_CALL {
        int WaiterCallId PK
        int RestaurantOrderId FK
        int CustomerId FK
        int CounterId FK
        string Status
    }
    COUNTER_SESSION {
        int CounterSessionId PK
        int CounterId FK
        int CustomerId FK
        datetime StartedAtUtc
        datetime EndedAtUtc
        decimal TotalAmount
    }
    OWNER {
        int OwnerId PK
        string Username
        string PasswordHash
    }
```

### Key design decisions

- **Table sessions are first-class.** Occupancy is persisted on `Counter`, while `CounterSession`
  stores every visit. Orders are rolled into the session by timestamp, so spend and order counts
  stay accurate even when a guest orders several times.
- **Dashboards detect genuine change.** Kitchen and waiter screens poll the database, diff record
  IDs against the last snapshot, and animate only new arrivals. The initial load is silent.
- **The cooldown is server-aware.** The three-minute waiter wait is restored from the latest active
  call in the database when the order-status page is re-entered.
- **QR access is tokenized.** Each counter stores a 64-character random token. Customer actions are
  validated against the order, guest, counter, and token together.
- **Short-lived data contexts.** Every service call creates and disposes its own context through
  `IDbContextFactory`, avoiding long-lived tracking in interactive circuits.
- **History is preserved.** Order lines snapshot the dish name and price, and deleting an ordered
  dish hides it instead of destroying sales history.

---

## Getting Started

> **TL;DR** — install the .NET 10 SDK and SQL Server, update the connection string, run
> `dotnet ef database update`, start the app, then open `/qr-codes` once to create the six table QR
> codes.

### Prerequisites

| Requirement | Notes |
| --- | --- |
| [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) | `dotnet --version` should report `10.x` |
| SQL Server 2019+ | Express, Developer, Standard, or LocalDB. The default connection targets `localhost\SQLEXPRESS` with Windows authentication. |
| Entity Framework Core CLI | `dotnet tool install --global dotnet-ef --version 10.*` |
| Modern browser | Chrome, Edge, Firefox, or Safari |

If you use the HTTPS launch profile, trust the development certificate once:

```bash
dotnet dev-certs https --trust
```

### 1. Clone the repository

```bash
git clone https://github.com/<your-username>/smart_restaurent.git
cd smart_restaurent
```

### 2. Configure the database

Open `Smart_restaurent/appsettings.json` and point `DefaultConnection` at your SQL Server instance.

**Windows authentication (default):**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=SmartDineDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
  }
}
```

**SQL Server authentication:**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=SmartDineDb;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=True"
  }
}
```

> [!TIP]
> Keep real credentials out of Git. Use **User Secrets**, environment variables, or
> `appsettings.Development.json` (already ignored) for local overrides.

### 3. Create and migrate the database

From the repository root:

```bash
cd Smart_restaurent
dotnet ef database update
```

This creates `SmartDineDb` and applies every migration:

| Migration | Purpose |
| --- | --- |
| `InitialRestaurantSchema` | Counters, customers, categories, menu items, orders, and order items |
| `AddWaiterCalls` | Customer assistance requests |
| `AddCounterOccupancy` | Table occupancy and counter session history |

> [!NOTE]
> The `Owners` table and the default owner account are provisioned automatically the first time
> the application starts.

### 4. Seed a starter menu (recommended)

The owner menu screen is designed to add dishes to existing categories. On a brand-new database,
run the SQL below once in SQL Server Management Studio or `sqlcmd` to create five starter
categories and a few dishes.

<details>
<summary><strong>Starter menu SQL (click to expand)</strong></summary>

```sql
USE SmartDineDb;

-- Categories (safe to re-run)
INSERT INTO Categories (CategoryName, IsActive)
SELECT v.CategoryName, 1
FROM (VALUES
    ('Pizza'),
    ('Burgers'),
    ('Sides'),
    ('Drinks'),
    ('Desserts')
) AS v(CategoryName)
WHERE NOT EXISTS (
    SELECT 1
    FROM Categories c
    WHERE c.CategoryName = v.CategoryName
);

-- Optional starter dishes (safe to re-run)
INSERT INTO MenuItems (CategoryId, Name, Description, Price, ImageUrl, IsAvailable)
SELECT c.CategoryId, v.Name, v.Description, v.Price, NULL, 1
FROM (VALUES
    ('Pizza',    'Margherita Pizza',   'Classic tomato, mozzarella and basil.', 199.00),
    ('Pizza',    'Paneer Tikka Pizza', 'Tandoori paneer, peppers and onions.',  249.00),
    ('Burgers',  'Veg Burger',         'Crispy veggie patty with fresh salad.', 119.00),
    ('Sides',    'French Fries',       'Golden, crispy and lightly salted.',     99.00),
    ('Drinks',   'Cold Coffee',        'Creamy iced coffee, freshly blended.',   89.00),
    ('Desserts', 'Chocolate Brownie',  'Warm brownie with a fudgy centre.',     129.00)
) AS v(CategoryName, Name, Description, Price)
JOIN Categories c ON c.CategoryName = v.CategoryName
WHERE NOT EXISTS (
    SELECT 1
    FROM MenuItems m
    WHERE m.CategoryId = c.CategoryId
      AND m.Name = v.Name
);
```

</details>

You can also add your own categories directly in SQL and then manage dishes from **Owner → Menu
Management**.

### 5. Run the application

```bash
dotnet run
```

Or with the HTTPS profile:

```bash
dotnet run --launch-profile https
```

| Profile | URL |
| --- | --- |
| HTTP | http://localhost:5090 |
| HTTPS | https://localhost:7186 |

### 6. Generate the table QR codes

Open **`/qr-codes`** (also available as **QR Code Management** in the owner sidebar) and click
**Refresh Codes** if needed.

This creates the six counters on first use, each with a secure QR token, and lets you:

- download each table QR as a PNG,
- download all six as a print-ready PDF, and
- open a table link directly to test the guest flow.

> [!IMPORTANT]
> QR codes encode the **current host URL**. If guests will scan from phones on the same network,
> run the app on your LAN address (for example `http://192.168.1.20:5090`) before generating the
> codes. For a real deployment, generate them from the public HTTPS URL.

### 7. Sign in

Open **`/owner/login`** and use the default credentials:

| Username | Password |
| --- | --- |
| `owner` | `owner123` |

> [!WARNING]
> Change the default owner credentials before deploying this project publicly. The account is
> created with a PBKDF2-SHA256 hash on first launch.

---

## Role Guide

### 📱 Guest — scan, order, track

1. Scan a table QR code (or open `/table/{qrToken}`).
2. Enter your name, 10-digit mobile number, and party size.
3. Browse the menu, search for dishes, filter by category, and add items to the cart.
4. Review the cart and place the order.
5. Follow the six-minute preparation countdown and live status on the order page.
6. Tap **Call Waiter** for assistance. The button locks for three minutes with a visible countdown.

### 👨‍🍳 Kitchen — cook, advance, complete

1. Open `/kitchen`.
2. New orders appear automatically; a fresh ticket flashes for five seconds.
3. Move each order through **Accept Order → Start Preparing → Mark Ready**.
4. Ready orders leave the kitchen queue and appear on the waiter dashboard.

### 🧑‍💼 Waiter — deliver and respond

1. Open `/waiter`.
2. **Ready Orders** lists everything waiting to be delivered.
3. Tap **Mark as Delivered** when the food reaches the table.
4. **Customer Calls** shows assistance requests. **Acknowledge** a call, then **Mark Completed**
   once the guest has been helped.
5. New calls are highlighted for three seconds so nothing is missed.

### 📊 Owner — run the restaurant

1. Sign in at `/owner/login`.
2. **Overview** — today's sales, orders, live counters, available dishes, and recent orders.
3. **Counter Availability** — see who is seated where, review current orders, and **Mark as Free**
   when a table finishes. Closed sessions appear in **Counter History** with totals.
4. **Menu Management** — add, edit, hide, or delete dishes and toggle availability.
5. **Orders** — search and filter the full order book.
6. **Customers** — review guest visits and spend.
7. **Reports** — analyse revenue, demand, peak hours, top dishes, counters, and customers; export
   any range to CSV.
8. **QR Code Management** — print or download table QR cards.

---

## Configuration

| Setting | Location | Default |
| --- | --- | --- |
| Database connection | `Smart_restaurent/appsettings.json` | `localhost\SQLEXPRESS`, Windows auth |
| Owner credentials | Created in `Owners` on first launch | `owner` / `owner123` |
| Kitchen refresh interval | `Components/Pages/KitchenDashboard.razor` | 2 seconds |
| Waiter refresh interval | `Components/Pages/WaiterDashboard.razor` | 3 seconds |
| Fresh-order highlight | `Components/Pages/KitchenDashboard.razor` | 5 seconds |
| New-call highlight | `Components/Pages/WaiterDashboard.razor` | 3 seconds |
| Preparation countdown | `Components/Pages/Customer/CreateOrderStatus.razor` | 6 minutes |
| Waiter-call cooldown | `Components/Pages/Customer/CreateOrderStatus.razor` | 3 minutes |
| Report time zone | `Services/OwnerReportService.cs` | IST (`Asia/Kolkata`) |

> The UI uses Indian Rupees (₹) and Indian Standard Time. Adjust the currency markup and the time
> zone service if your restaurant operates elsewhere.

---

## Project Structure

```text
smart_restaurent/
├── README.md
└── Smart_restaurent/
    ├── Components/
    │   ├── Layout/
    │   │   ├── CustomerLayout.razor
    │   │   ├── MainLayout.razor
    │   │   └── OwnerLayout.razor
    │   ├── Pages/
    │   │   ├── Customer/
    │   │   │   ├── CustomerStart.razor      # QR registration
    │   │   │   ├── Menu.razor               # Menu, cart and checkout
    │   │   │   └── CreateOrderStatus.razor  # Tracking, countdown, waiter call
    │   │   ├── KitchenDashboard.razor
    │   │   ├── WaiterDashboard.razor
    │   │   ├── OwnerLogin.razor
    │   │   ├── OwnerDashboard.razor         # Overview, counters, menu, orders, customers
    │   │   ├── OwnerReports.razor
    │   │   ├── QrCodes.razor
    │   │   ├── RestaurantLanding.razor
    │   │   └── NotFound.razor
    │   ├── App.razor
    │   ├── Routes.razor
    │   └── _Imports.razor
    ├── Data/
    │   └── ApplicationDbContext.cs
    ├── Migrations/
    ├── Models/
    │   ├── Category.cs
    │   ├── Counter.cs
    │   ├── CounterSession.cs
    │   ├── Customer.cs
    │   ├── MenuItem.cs
    │   ├── OrderItem.cs
    │   ├── Owner.cs
    │   ├── RestaurantOrder.cs
    │   └── WaiterCall.cs
    ├── Services/
    │   ├── CounterAvailabilityService.cs
    │   ├── CounterQrService.cs
    │   ├── CounterService.cs
    │   ├── CustomerService.cs
    │   ├── CustomerSession.cs
    │   ├── KitchenOrderService.cs
    │   ├── MenuService.cs
    │   ├── OrderService.cs
    │   ├── CreateOrderTrackingService.cs
    │   ├── OwnerAuthService.cs
    │   ├── OwnerDashboardService.cs
    │   ├── OwnerMenuService.cs
    │   ├── OwnerReportService.cs
    │   ├── OwnerSession.cs
    │   ├── QrPdfService.cs
    │   ├── WaiterCallService.cs
    │   └── WaiterDashboardService.cs
    ├── wwwroot/
    ├── appsettings.json
    ├── Program.cs
    └── Smart_restaurent.csproj
```

---

## Implementation Notes

| Area | How it works |
| --- | --- |
| **QR security** | Each counter owns a 32-byte random token (64 hex characters). Orders are verified against the order ID, guest ID, counter ID, and token. |
| **Table occupancy** | Registration and the first order open a session. The owner's **Mark as Free** action closes it and snapshots order count and revenue. |
| **Live dashboards** | `PeriodicTimer` loops refresh kitchen and waiter data; cancellation tokens keep circuit disposal clean. |
| **Highlighting** | New record IDs are diffed against a known set, animated with scoped CSS, then removed after 5s (kitchen) or 3s (waiter). |
| **Waiter cooldown** | The button is disabled while the latest `Pending`/`Accepted` call is younger than three minutes; the remaining time is computed from the database timestamp. |
| **Order integrity** | `RestaurantOrder` + `OrderItem` store the dish name and unit price at order time, so later menu edits never rewrite history. |
| **Menu deletion** | Dishes with order history are hidden rather than deleted, preserving referential and financial history. |
| **Reporting** | UTC data is converted to IST, grouped into flexible ranges, and exported as a CSV built in memory. |
| **PDF cards** | QuestPDF composes six print-ready QR cards; `QRCoder` renders the PNGs. |

---

## Troubleshooting

| Problem | Fix |
| --- | --- |
| Cannot connect to SQL Server | Confirm the SQL Server service is running and the server name matches your instance (for example `localhost\SQLEXPRESS`). |
| `dotnet ef` is not recognized | Install or update the global tool: `dotnet tool install --global dotnet-ef --version 10.*`. Restart the terminal. |
| Login table is missing | Start the application once. `EnsureDefaultOwnerAsync` creates `Owners` and the default account. |
| The menu is empty | Run the [starter menu SQL](#4-seed-a-starter-menu-recommended) or add categories in SQL, then add dishes in **Owner → Menu Management**. |
| QR codes open localhost on a phone | Regenerate them from a LAN or public URL; the QR encodes the host used when it was generated. |
| HTTPS certificate warning | Run `dotnet dev-certs https --trust` and restart the browser. |
| No new-order animation | The kitchen page seeds existing orders on first load by design; only genuinely new orders flash. |

---

## Roadmap

- [ ] Role-based authentication for kitchen and waiter portals
- [ ] Push updates through SignalR groups instead of timed polling
- [ ] Online payments and split bills
- [ ] Menu category management in the owner UI
- [ ] Docker Compose setup with SQL Server
- [ ] Automated tests (service unit tests + Playwright flows)
- [ ] Multi-branch / multi-restaurant support
- [ ] Email or SMS order notifications

---

## Contributing

Contributions, ideas, and bug reports are welcome.

1. Fork the repository.
2. Create a branch: `git checkout -b feature/your-feature`.
3. Commit using clear messages: `git commit -m "feat: add split billing"`.
4. Push: `git push origin feature/your-feature`.
5. Open a pull request describing the change and how you tested it.

Please keep the existing service-layer pattern, avoid committing secrets, and include a migration
for any schema change.

---

## License

No license file is included in this repository. The source is published for learning and
portfolio review, so please contact the repository owner before redistributing it or using it
commercially.

---

## Acknowledgements

- [.NET](https://dotnet.microsoft.com/) and [Blazor](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor)
- [Entity Framework Core](https://learn.microsoft.com/ef/core/)
- [QRCoder](https://github.com/codebude/QRCoder)
- [QuestPDF](https://www.questpdf.com/) — used under the Community license
- [Shields.io](https://shields.io/) for the project badges

<div align="center">

---

**SmartDine** — good food, smart service.

If this project helped you, consider giving it a ⭐.

</div>
