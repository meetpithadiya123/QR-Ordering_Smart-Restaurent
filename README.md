<div align="center">

<br />

# 🍽️ SmartDine

**From the first QR scan to the final report — restaurant operations, beautifully connected.**

A full-stack dine-in restaurant management platform built with **.NET 10**, **Blazor**, and **SQL Server**.  
Guests order from their table, kitchens and waiters run on live dashboards, and owners track every table, order, and rupee in real time.

<br />

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Blazor](https://img.shields.io/badge/Blazor-Interactive%20Server-512BD4?style=for-the-badge&logo=blazor&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor)
[![EF Core](https://img.shields.io/badge/EF%20Core-10.0-68217A?style=for-the-badge)](https://learn.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-SmartDineDb-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![QuestPDF](https://img.shields.io/badge/QuestPDF-Community-F59E0B?style=for-the-badge)](https://www.questpdf.com/)
[![PRs Welcome](https://img.shields.io/badge/PRs-Welcome-10B981?style=for-the-badge)](#contributing)

<br />

<p>
  <a href="#-overview"><strong>Overview</strong></a> &nbsp;•&nbsp;
  <a href="#-features"><strong>Features</strong></a> &nbsp;•&nbsp;
  <a href="#-tech-stack"><strong>Tech Stack</strong></a> &nbsp;•&nbsp;
  <a href="#-architecture"><strong>Architecture</strong></a> &nbsp;•&nbsp;
  <a href="#-getting-started"><strong>Getting Started</strong></a> &nbsp;•&nbsp;
  <a href="#-role-guide"><strong>Role Guide</strong></a> &nbsp;•&nbsp;
  <a href="#-project-structure"><strong>Structure</strong></a>
</p>

</div>

---

## ✨ Overview

**SmartDine** unifies the entire dine-in restaurant workflow inside a single web application. Each table (**Counter**) has a cryptographically secured QR code. Guests scan, register, and order straight from their phone. Orders stream to the kitchen display, follow a strict preparation lifecycle, and alert waiters for delivery — while the owner monitors live table occupancy, revenue analytics, printable QR cards, and CSV reports.

> **No mobile app. No third-party commissions. No paper order slips.**  
> Built for real service: token-verified QR entry, immutable order-line pricing snapshots, automatic table session rollups, and dedicated dashboards tuned for busy shifts.

### Core Concepts

| Concept | Description |
| :--- | :--- |
| **Counter** | A physical table with a unique 64-character QR token. Six counters are provisioned automatically on first QR generation. |
| **Counter Session** | A single guest visit at a table — opens on registration/first order and closes when the owner marks the table free. |
| **Order Lifecycle** | `Placed` ➔ `Accepted` ➔ `Preparing` ➔ `Ready` ➔ `Delivered` |
| **Waiter Call** | Table-linked assistance request with spam protection: `Pending` ➔ `Accepted` ➔ `Completed` |
| **Guest** | A visit-scoped customer record storing name, 10-digit mobile number, and party size. |

<!--
## 📸 Preview
Add screenshots inside `docs/screenshots/` and embed them in a 2-column table here:
Customer Menu · Kitchen Display · Waiter Alert · Owner Counter Board · Reports · QR Manager
-->

---

## 🚀 Features

<table>
  <tr>
    <td width="50%" valign="top">
      <h3>📱 Guest Experience</h3>
      <ul>
        <li><strong>Scan-to-Order:</strong> Token-verified table registration via QR scan.</li>
        <li><strong>Quick Onboarding:</strong> Name, 10-digit mobile number, and party size.</li>
        <li><strong>Digital Menu:</strong> Category filters with counts, live search, dish cards, and slide-out cart.</li>
        <li><strong>Live Tracking:</strong> 6-minute prep countdown and real-time order status timeline.</li>
        <li><strong>Call Waiter:</strong> One-tap assistance with a server-backed <strong>3-minute cooldown</strong> timer.</li>
        <li><strong>Mobile-First UI:</strong> Designed for effortless one-handed browsing.</li>
      </ul>
    </td>
    <td width="50%" valign="top">
      <h3>👨‍🍳 Kitchen Display</h3>
      <ul>
        <li><strong>Live Order Queue:</strong> Auto-refreshes every <strong>2 seconds</strong>.</li>
        <li><strong>Fresh-Order Alert:</strong> Newly arrived orders flash for <strong>5 seconds</strong> with a "New order" banner (silent on initial load).</li>
        <li><strong>Strict State Machine:</strong> Enforces valid transitions: <code>Accept → Start Preparing → Mark Ready</code>.</li>
        <li><strong>Service-Ready Cards:</strong> Table, guest, timestamp, items, and quantities at a glance.</li>
        <li><strong>Kanban Columns:</strong> Clean separation across <em>New Order</em>, <em>Preparing</em>, and <em>Completed</em>.</li>
      </ul>
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <h3>🧑‍💼 Waiter Dashboard</h3>
      <ul>
        <li><strong>Ready Queue:</strong> Displays all dishes ready for table delivery with guest details.</li>
        <li><strong>One-Tap Delivery:</strong> Marking an order delivered syncs instantly across all portals.</li>
        <li><strong>Customer Calls:</strong> Acknowledge and complete live table assistance requests.</li>
        <li><strong>New-Call Highlight:</strong> Flashes new alerts for <strong>3 seconds</strong> so nothing gets missed.</li>
        <li><strong>Live Sync:</strong> Polls automatically every <strong>3 seconds</strong>.</li>
      </ul>
    </td>
    <td width="50%" valign="top">
      <h3>📊 Owner Control Room</h3>
      <ul>
        <li><strong>Secure Login:</strong> PBKDF2-SHA256 password hashing with scoped owner sessions.</li>
        <li><strong>Live KPIs:</strong> Today's orders, sales, active/ready orders, active counters, and recent activity.</li>
        <li><strong>Counter Board & History:</strong> Live table occupancy, spend rollups, one-click <em>Mark as Free</em>, and permanent session logs.</li>
        <li><strong>Menu & Order Manager:</strong> Add/edit/hide dishes (safely preserving order history) and filter all orders.</li>
        <li><strong>BI & Exports:</strong> Revenue trends, peak hours, top dishes, top customers, and <strong>CSV export</strong>.</li>
        <li><strong>QR Studio:</strong> Generate 6 secure table QRs, export individual PNGs, or download a <strong>6-page print-ready PDF</strong>.</li>
      </ul>
    </td>
  </tr>
</table>

### 🔐 Engineering Highlights

- **Cryptographic QR Security:** 64-character random tokens per table; every customer action is validated server-side against order, guest, counter, and token.
- **Time-Zone Aware:** Persists UTC timestamps with IST-aware (`Asia/Kolkata`) analytics and reporting.
- **Scalable Data Access:** Short-lived `DbContext` instances via `IDbContextFactory` to prevent tracking leaks across SignalR circuits.
- **Zero Frontend Build Step:** Scoped CSS, inline SVGs, and modular Razor components with a clean single-responsibility service layer.

---

## 🛠️ Tech Stack

| Layer | Technology |
| :--- | :--- |
| **Runtime** | .NET 10 |
| **Framework** | ASP.NET Core + Blazor Web App (Interactive Server) |
| **UI & Styling** | Razor Components, Scoped CSS, Responsive Grid, Inline SVGs |
| **Real-Time Layer** | Blazor Server SignalR Circuit |
| **ORM & Database** | Entity Framework Core 10 + SQL Server (`SmartDineDb`) |
| **QR & PDF Engine** | QRCoder 1.9 & QuestPDF 2026.9 (Community License) |
| **Security** | PBKDF2-SHA256 (100,000 iterations) + Scoped Owner Session |

---

## 🏗️ Architecture

```mermaid
flowchart LR
    subgraph Clients["Client Portals"]
        C["📱 Customer<br/>QR Menu · Order Tracking"]
        K["👨‍🍳 Kitchen<br/>/kitchen"]
        WA["🧑‍💼 Waiter<br/>/waiter"]
        O["📊 Owner<br/>/owner"]
    end

    subgraph Server["ASP.NET Core 10 · Blazor Server"]
        UI["Razor Components<br/>Scoped CSS"]
        SVC["Domain Services<br/>Orders · Kitchen · Waiter<br/>Counters · Reports"]
        EF["EF Core 10<br/>IDbContextFactory"]
        UI --> SVC
        SVC --> EF
    end

    C -->|SignalR Circuit| UI
    K -->|SignalR Circuit| UI
    WA -->|SignalR Circuit| UI
    O -->|SignalR Circuit| UI

    EF --> DB[("SQL Server<br/>SmartDineDb")]
    SVC --> FILES["QRCoder · QuestPDF<br/>PNG & Print PDFs"]
```

<details>
<summary><strong>📐 View Entity Relationship Diagram (ER Diagram)</strong></summary>

<br />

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

</details>

### Key Design Decisions

- **First-Class Table Sessions:** Live occupancy lives on `Counter`, while `CounterSession` archives every visit's order count, duration, and total spend.
- **Diff-Based Live Alerts:** Dashboards compare incoming record IDs against the previous snapshot so only genuinely new arrivals animate.
- **Server-Aware Cooldown:** The 3-minute waiter-call lock is computed from the latest active database timestamp, surviving page refreshes.
- **Immutable Sales History:** Order lines snapshot dish names and prices; deleting an ordered dish soft-hides it instead of breaking reports.

---

## ⚡ Getting Started

> [!TIP]
> **Quick Summary:** Install .NET 10 SDK & SQL Server ➔ run `dotnet ef database update` ➔ launch the app ➔ visit `/qr-codes` once to provision the six table QR codes.

### Prerequisites

| Requirement | Notes |
| :--- | :--- |
| [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) | Verify with `dotnet --version` (`10.x`) |
| SQL Server 2019+ | Express, Developer, Standard, or LocalDB |
| EF Core CLI | `dotnet tool install --global dotnet-ef --version 10.*` |
| Modern Browser | Chrome, Edge, Firefox, or Safari |

*(Optional)* Trust the local HTTPS development certificate once:

```bash
dotnet dev-certs https --trust
```

### 1. Clone the repository

```bash
git clone [https://github.com/](https://github.com/)<your-username>/smart_restaurent.git
cd smart_restaurent
```

### 2. Create and migrate the database

```bash
cd Smart_restaurent
dotnet ef database update
```

| Migration | Purpose |
| :--- | :--- |
| `InitialRestaurantSchema` | Counters, customers, categories, menu items, orders, and order items |
| `AddWaiterCalls` | Customer assistance requests |
| `AddCounterOccupancy` | Table occupancy tracking and counter session history |

> [!NOTE]
> The `Owners` table and default owner account are created automatically on first application startup.

### 3. Seed a starter menu *(recommended)*

Run the SQL script below once in SSMS or `sqlcmd` to seed five starter categories and sample dishes:

<details>
<summary><strong>📜 Expand Starter Menu SQL</strong></summary>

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

-- Starter dishes (safe to re-run)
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

### 4. Run the application

```bash
# HTTP
dotnet run

# HTTPS
dotnet run --launch-profile https
```

| Profile | URL |
| :--- | :--- |
| **HTTP** | `http://localhost:5090` |
| **HTTPS** | `https://localhost:7186` |

### 5. Generate table QR codes

Navigate to **`/qr-codes`** (or **QR Code Management** in the owner sidebar) to initialize all six table counters. From here you can download individual PNGs, export a 6-page print-ready PDF, or open a table link directly to test the guest flow.

> [!IMPORTANT]
> QR codes encode the **current host URL**. To scan from mobile devices on your Wi-Fi, launch the app on your LAN IP (e.g., `http://192.168.1.20:5090`) before generating codes. In production, generate them from your public HTTPS domain.

### 6. Sign in to the Owner Portal

Open **`/owner/login`** with the default credentials:

| Username | Password |
| :--- | :--- |
| `owner` | `owner123` |

> [!WARNING]
> Update the default owner credentials before deploying publicly.

---

## 🧭 Role Guide

| Role | Route | Core Workflow |
| :--- | :--- | :--- |
| **📱 Guest** | `/table/{qrToken}` | Scan QR ➔ register (name, mobile, party size) ➔ browse menu & checkout ➔ track 6-min prep timer ➔ tap **Call Waiter** (3-min cooldown). |
| **👨‍🍳 Kitchen** | `/kitchen` | Watch live incoming tickets (5s flash on new orders) ➔ advance orders through **Accept ➔ Start Preparing ➔ Mark Ready**. |
| **🧑‍💼 Waiter** | `/waiter` | Deliver **Ready Orders** with one tap ➔ **Acknowledge** and **Complete** live customer assistance calls (3s flash on new calls). |
| **📊 Owner** | `/owner/login` | Monitor daily KPIs ➔ track table occupancy & **Mark as Free** ➔ manage menu & orders ➔ export BI reports to CSV ➔ print QR cards. |

---

## ⚙️ Configuration

| Setting | File | Default |
| :--- | :--- | :--- |
| Owner credentials | Auto-seeded in `Owners` on first run | `owner` / `owner123` |
| Kitchen refresh / flash | `Components/Pages/KitchenDashboard.razor` | `2s` poll / `5s` highlight |
| Waiter refresh / flash | `Components/Pages/WaiterDashboard.razor` | `3s` poll / `3s` highlight |
| Prep timer / Call cooldown | `Components/Pages/Customer/CreateOrderStatus.razor` | `6 min` / `3 min` |
| Reporting time zone | `Services/OwnerReportService.cs` | IST (`Asia/Kolkata`) |

> Currency defaults to Indian Rupees (`₹`) and time zone to IST. Update the UI markup and `OwnerReportService` to localize for other regions.

---

## 📂 Project Structure

<details>
<summary><strong>Click to view full directory tree</strong></summary>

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
    │   │   │   ├── Menu.razor               # Menu, cart & checkout
    │   │   │   └── CreateOrderStatus.razor  # Tracking, countdown & waiter call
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
    │   ├── Category.cs · Counter.cs · CounterSession.cs
    │   ├── Customer.cs · MenuItem.cs · OrderItem.cs
    │   └── Owner.cs · RestaurantOrder.cs · WaiterCall.cs
    ├── Services/
    │   ├── CounterAvailabilityService.cs · CounterQrService.cs · CounterService.cs
    │   ├── CustomerService.cs · CustomerSession.cs · MenuService.cs
    │   ├── OrderService.cs · CreateOrderTrackingService.cs
    │   ├── KitchenOrderService.cs · WaiterCallService.cs · WaiterDashboardService.cs
    │   ├── OwnerAuthService.cs · OwnerDashboardService.cs · OwnerMenuService.cs
    │   └── OwnerReportService.cs · OwnerSession.cs · QrPdfService.cs
    ├── wwwroot/
    ├── appsettings.json
    ├── Program.cs
    └── Smart_restaurent.csproj
```

</details>

---

## 🔍 Implementation Notes

| Area | Details |
| :--- | :--- |
| **QR Security** | 32-byte random token (64 hex chars) per counter; validated against order, guest, counter, and token. |
| **Live Polling** | `PeriodicTimer` loops with cancellation tokens ensure clean SignalR circuit disposal. |
| **Order Integrity** | `OrderItem` snapshots dish name and unit price at checkout so menu updates never alter historical bills. |
| **Soft-Delete Menu** | Dishes with past orders are hidden instead of deleted, protecting financial and relational integrity. |
| **PDF & CSV Exports** | QuestPDF composes 6 print-ready QR cards; BI reports convert UTC to IST and stream CSVs in memory. |

---

## 🩺 Troubleshooting

| Issue | Solution |
| :--- | :--- |
| `dotnet ef` not recognized | Install globally via `dotnet tool install --global dotnet-ef --version 10.*` and restart your terminal. |
| Missing `Owners` table | Launch the app once; `EnsureDefaultOwnerAsync` provisions the table and default account automatically. |
| Empty menu | Run the [Starter Menu SQL](#3-seed-a-starter-menu-recommended) or add categories in SQL, then manage dishes in **Owner → Menu Management**. |
| QR opens `localhost` on phones | Regenerate QR codes while running on your LAN IP or public HTTPS URL. |
| HTTPS certificate warning | Run `dotnet dev-certs https --trust` and restart your browser. |
| No flash on existing orders | Expected behavior — existing orders are seeded silently on load; only newly placed orders flash. |

---

## 🗺️ Roadmap

- [ ] Role-based authentication for kitchen and waiter portals
- [ ] Real-time SignalR push groups replacing timed polling
- [ ] Online payments and split-bill checkout
- [ ] Category management inside the Owner UI
- [ ] Docker Compose setup with SQL Server
- [ ] Automated unit tests & Playwright E2E flows
- [ ] Multi-branch restaurant support
- [ ] Email & SMS order notifications

---

## 🤝 Contributing

Contributions, feature ideas, and bug reports are always welcome!

1. **Fork** the repository.
2. **Create** your feature branch: `git checkout -b feature/your-feature`
3. **Commit** your changes: `git commit -m "feat: add split billing"`
4. **Push** to the branch: `git push origin feature/your-feature`
5. **Open** a Pull Request with a brief summary and testing notes.

> Please follow the existing service-layer pattern, avoid committing secrets, and include an EF Core migration for any schema changes.

---

## 📄 License & Acknowledgements

No license file is included in this repository. The source is published for learning and portfolio review — please contact the repository owner before commercial use or redistribution.

Built with [.NET](https://dotnet.microsoft.com/) · [Blazor](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor) · [EF Core](https://learn.microsoft.com/ef/core/) · [QRCoder](https://github.com/codebude/QRCoder) · [QuestPDF](https://www.questpdf.com/) · [Shields.io](https://shields.io/)

<br />

<div align="center">

**🍽️ SmartDine** — *Good food, smart service.*

If you found this project useful, consider giving it a ⭐!

</div>
