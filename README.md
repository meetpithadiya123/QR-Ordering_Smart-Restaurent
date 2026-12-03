<div align="center">

<img src="https://capsule-render.vercel.app/api?type=waving&height=220&color=0:6366F1,50:EC4899,100:F59E0B&text=SmartDine&fontColor=ffffff&fontSize=72&fontAlignY=38&desc=Scan%20%E2%80%A2%20Order%20%E2%80%A2%20Serve%20%E2%80%A2%20Analyze&descSize=20&descAlignY=60&animation=fadeIn" alt="SmartDine banner" width="100%" />

<a href="https://github.com/"><img src="https://readme-typing-svg.demolab.com?font=Fira+Code&weight=600&size=20&duration=3000&pause=900&color=EC4899&center=true&vCenter=true&width=720&lines=From+the+first+QR+scan+to+the+final+report;Live+kitchen+%26+waiter+dashboards;Real-time+revenue+analytics+for+owners;No+app.+No+commissions.+No+paper+slips." alt="Typing animation" /></a>

<br />

**A full-stack dine-in restaurant management platform built with .NET 10, Blazor and SQL Server.**
Guests order from their table, kitchens and waiters run on live dashboards,
and owners track every table, order, and rupee in real time.

<br />

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Blazor](https://img.shields.io/badge/Blazor-Interactive%20Server-512BD4?style=for-the-badge&logo=blazor&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor)
[![EF Core](https://img.shields.io/badge/EF%20Core-10.0-68217A?style=for-the-badge)](https://learn.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-SmartDineDb-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![QuestPDF](https://img.shields.io/badge/QuestPDF-Community-F59E0B?style=for-the-badge)](https://www.questpdf.com/)
[![PRs Welcome](https://img.shields.io/badge/PRs-Welcome-10B981?style=for-the-badge)](#-contributing)

<br />

<a href="#-quick-start-in-60-seconds"><img src="https://img.shields.io/badge/🚀_QUICK_START-6366F1?style=for-the-badge&labelColor=1E1B4B" alt="Quick Start" /></a>
<a href="#-features"><img src="https://img.shields.io/badge/✨_FEATURES-EC4899?style=for-the-badge&labelColor=500724" alt="Features" /></a>
<a href="#-architecture"><img src="https://img.shields.io/badge/🏗️_ARCHITECTURE-10B981?style=for-the-badge&labelColor=064E3B" alt="Architecture" /></a>
<a href="#-role-guide"><img src="https://img.shields.io/badge/🧭_ROLE_GUIDE-F59E0B?style=for-the-badge&labelColor=451A03" alt="Role Guide" /></a>

<br /><br />

<table>
  <tr>
    <td align="center" width="140"><h2>4</h2><sub><b>Live Portals</b></sub></td>
    <td align="center" width="140"><h2>6</h2><sub><b>Secure Table QRs</b></sub></td>
    <td align="center" width="140"><h2>5</h2><sub><b>Order Stages</b></sub></td>
    <td align="center" width="140"><h2>64</h2><sub><b>Char QR Tokens</b></sub></td>
    <td align="center" width="140"><h2>0</h2><sub><b>Commissions</b></sub></td>
  </tr>
</table>

<br />

<p>
  <a href="#-overview"><strong>Overview</strong></a> &nbsp;•&nbsp;
  <a href="#-how-it-works"><strong>How It Works</strong></a> &nbsp;•&nbsp;
  <a href="#-features"><strong>Features</strong></a> &nbsp;•&nbsp;
  <a href="#%EF%B8%8F-tech-stack"><strong>Tech Stack</strong></a> &nbsp;•&nbsp;
  <a href="#%EF%B8%8F-architecture"><strong>Architecture</strong></a> &nbsp;•&nbsp;
  <a href="#-getting-started"><strong>Getting Started</strong></a> &nbsp;•&nbsp;
  <a href="#-role-guide"><strong>Role Guide</strong></a> &nbsp;•&nbsp;
  <a href="#-project-structure"><strong>Structure</strong></a>
</p>

</div>

---

## 🚀 Quick Start in 60 Seconds

```bash
git clone https://github.com/<your-username>/smart_restaurent.git
cd smart_restaurent/Smart_restaurent
dotnet ef database update
dotnet run
```

Then open **`http://localhost:5090`** ➔ visit **`/qr-codes`** once to provision the six table QRs ➔ sign in at **`/owner/login`** with `owner` / `owner123`.

> [!TIP]
> Need the full walkthrough (prerequisites, starter menu SQL, LAN testing)? Jump to [Getting Started](#-getting-started).

---

## ✨ Overview

**SmartDine** unifies the entire dine-in restaurant workflow inside a single web application. Each table (**Counter**) has a cryptographically secured QR code. Guests scan, register, and order straight from their phone. Orders stream to the kitchen display, follow a strict preparation lifecycle, and alert waiters for delivery — while the owner monitors live table occupancy, revenue analytics, printable QR cards, and CSV reports.

> **No mobile app. No third-party commissions. No paper order slips.**
> Built for real service: token-verified QR entry, immutable order-line pricing snapshots, automatic table session rollups, and dedicated dashboards tuned for busy shifts.

### 🔄 How It Works

```mermaid
flowchart LR
    A["📱 Guest scans<br/>table QR"] --> B["📝 Registers<br/>name · mobile · party"]
    B --> C["🍕 Orders from<br/>digital menu"]
    C --> D["👨‍🍳 Kitchen<br/>Accept → Prepare → Ready"]
    D --> E["🧑‍💼 Waiter<br/>delivers to table"]
    E --> F["📊 Owner sees<br/>revenue & reports"]

    style A fill:#6366F1,stroke:#4338CA,color:#fff
    style B fill:#8B5CF6,stroke:#6D28D9,color:#fff
    style C fill:#EC4899,stroke:#BE185D,color:#fff
    style D fill:#F59E0B,stroke:#B45309,color:#fff
    style E fill:#10B981,stroke:#047857,color:#fff
    style F fill:#0EA5E9,stroke:#0369A1,color:#fff
```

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

<p align="center">
  <em>Four dedicated portals engineered as a unified, real-time restaurant ecosystem.</em>
</p>

<br />

<table>
  <tr>
    <td width="50%" valign="top">
      <div align="center">
        <br />
        <img src="https://img.shields.io/badge/📱_GUEST_EXPERIENCE-SCAN_•_ORDER_•_TRACK-6366F1?style=for-the-badge&labelColor=1E1B4B" alt="Guest Experience" />
        <br />
        <sub><em>Frictionless mobile-first dining straight from the table</em></sub>
      </div>
      <br />
      <blockquote>
        <ul>
          <li><strong>Scan-to-Order:</strong> Token-verified table registration via QR scan.</li>
          <li><strong>Quick Onboarding:</strong> Name, <code>10-digit</code> mobile number, and party size.</li>
          <li><strong>Digital Menu:</strong> Category filters with counts, live search, dish cards, and slide-out cart.</li>
          <li><strong>Live Tracking:</strong> <code>6-min</code> prep countdown and real-time order status timeline.</li>
          <li><strong>Call Waiter:</strong> One-tap assistance with a server-backed <code>3-min</code> cooldown timer.</li>
          <li><strong>Mobile-First UI:</strong> Built for effortless one-handed browsing.</li>
        </ul>
      </blockquote>
    </td>
    <td width="50%" valign="top">
      <div align="center">
        <br />
        <img src="https://img.shields.io/badge/👨‍🍳_KITCHEN_DISPLAY-LIVE_KANBAN_QUEUE-F59E0B?style=for-the-badge&labelColor=451A03" alt="Kitchen Display" />
        <br />
        <sub><em>Zero-lag ticket flow built for peak service hours</em></sub>
      </div>
      <br />
      <blockquote>
        <ul>
          <li><strong>Live Order Queue:</strong> Auto-refreshes every <code>2s</code>.</li>
          <li><strong>Fresh-Order Alert:</strong> New tickets flash for <code>5s</code> with a <em>"New order"</em> banner (silent on initial load).</li>
          <li><strong>Strict State Machine:</strong> Enforces valid transitions:<br /><code>Accept</code> ➔ <code>Start Preparing</code> ➔ <code>Mark Ready</code></li>
          <li><strong>Service-Ready Cards:</strong> Table, guest, timestamp, items, and quantities at a glance.</li>
          <li><strong>Kanban Columns:</strong> Clean separation across <em>New Order</em>, <em>Preparing</em>, and <em>Completed</em>.</li>
        </ul>
      </blockquote>
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <div align="center">
        <br />
        <img src="https://img.shields.io/badge/🧑‍💼_WAITER_DASHBOARD-DELIVER_&_ASSIST-10B981?style=for-the-badge&labelColor=064E3B" alt="Waiter Dashboard" />
        <br />
        <sub><em>Instant floor coordination between kitchen and tables</em></sub>
      </div>
      <br />
      <blockquote>
        <ul>
          <li><strong>Ready Queue:</strong> Displays all dishes ready for table delivery with guest details.</li>
          <li><strong>One-Tap Delivery:</strong> Marking an order delivered syncs instantly across all portals.</li>
          <li><strong>Customer Calls:</strong> Acknowledge and complete live table assistance requests.</li>
          <li><strong>New-Call Highlight:</strong> Flashes incoming alerts for <code>3s</code> so nothing gets missed.</li>
          <li><strong>Live Sync:</strong> Polls automatically every <code>3s</code>.</li>
        </ul>
      </blockquote>
    </td>
    <td width="50%" valign="top">
      <div align="center">
        <br />
        <img src="https://img.shields.io/badge/📊_OWNER_CONTROL_ROOM-LIVE_BI_&_OPS-EC4899?style=for-the-badge&labelColor=500724" alt="Owner Control Room" />
        <br />
        <sub><em>Complete command over tables, menu, revenue, and QR assets</em></sub>
      </div>
      <br />
      <blockquote>
        <ul>
          <li><strong>Secure Login:</strong> <code>PBKDF2-SHA256</code> password hashing with scoped owner sessions.</li>
          <li><strong>Live KPIs:</strong> Today's orders, sales, active/ready orders, active counters, and recent activity.</li>
          <li><strong>Counter Board &amp; History:</strong> Live table occupancy, spend rollups, one-click <em>Mark as Free</em>, and session logs.</li>
          <li><strong>Menu &amp; Order Manager:</strong> Add/edit/hide dishes (preserving order history) and filter all orders.</li>
          <li><strong>BI &amp; Exports:</strong> Revenue trends, peak hours, top dishes, top customers, and <code>CSV</code> export.</li>
          <li><strong>QR Studio:</strong> Generate <code>6</code> secure table QRs, export PNGs, or download a <code>6-page</code> print-ready PDF.</li>
        </ul>
      </blockquote>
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
git clone https://github.com/<your-username>/smart_restaurent.git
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

<br />

<img src="https://capsule-render.vercel.app/api?type=waving&height=120&color=0:F59E0B,50:EC4899,100:6366F1&section=footer" alt="footer wave" width="100%" />

</div>
