# CyberHash — Cybersecurity E-Commerce Platform

A full-stack **ASP.NET Core MVC** e-commerce web application for buying and selling cybersecurity products. Built with the Repository Pattern, Entity Framework Core with SQL Server, ASP.NET Identity authentication and a responsive Bootstrap frontend.

**"CyberHash — Your Shield in the Digital Realm."**

## Features

- **Product Catalogue** — Browse cybersecurity products (Symantec, CrowdStrike, McAfee, Darktrace, Cisco Umbrella, Check Point SandBlast, Fortinet FortiGate and more) with images, descriptions and prices
- **Trending Products** — Homepage highlights flagged trending products
- **Product Detail Pages** — Individual product view with Add to Cart functionality and product ratings
- **Shopping Cart** — Session-based cart with add/remove items and real-time total calculation
- **User Authentication** — Register, login and logout via ASP.NET Identity with secure password hashing
- **Protected Checkout** — `[Authorize]` attribute ensures only logged-in users can proceed to checkout
- **Shipping Address Form** — Validated checkout form collecting first name, last name, email, phone and address
- **Order Confirmation** — Order placed successfully page with call-to-action to continue shopping
- **Contact Page** — Contact form for customer enquiries
- **SQL Injection Prevention** — Parameterised queries via Entity Framework Core throughout
- **Responsive Design** — Bootstrap 5 grid works across desktop, tablet and mobile

## Architecture

The application follows the **Repository Pattern** for clean separation of concerns, with dependency injection wiring all services at startup.

```
CyberHash/
├── Controllers/                    ← MVC controllers
│   ├── HomeController.cs
│   ├── ProductsController.cs
│   ├── ShoppingCartController.cs
│   ├── OrdersController.cs         ← [Authorize] protected
│   └── ContactController.cs
├── Models/
│   ├── Interface/                  ← Repository interfaces
│   │   ├── IProductRepository.cs
│   │   ├── IShoppingCartRepository.cs
│   │   └── IOrderRepository.cs
│   ├── Services/                   ← Concrete implementations
│   │   ├── ProductRepository.cs
│   │   ├── ShoppingCartRepository.cs
│   │   └── OrderRepository.cs
│   ├── Product.cs
│   ├── ShoppingCartItem.cs
│   ├── Order.cs
│   └── OrderDetail.cs
├── Data/
│   └── ShopDbContext.cs            ← EF Core DbContext (IdentityDbContext)
├── Migrations/                     ← 8 EF Core migrations
├── Areas/Identity/                 ← ASP.NET Identity pages (Login, Register, Logout)
├── Views/                          ← Razor views
└── wwwroot/                        ← Static assets
```

### Data Flow

```
Browser → Controller → Repository Interface → Repository Service → EF Core → SQL Server
                ↑                                                              ↓
             Razor View ← Controller ← Repository Interface ← DbContext ←────┘
```

### Auth & Security

```
Register/Login → ASP.NET Identity → Hashed password in AspNetUsers table
                                          ↓
User visits /Orders/Checkout → [Authorize] → Not logged in → Redirect to /Login
                                          ↓
                              Logged in → Access granted → Place order → Clear cart
```

## Tech Stack

| Technology | Version | Usage |
|------------|---------|-------|
| **ASP.NET Core MVC** | .NET 6+ | Web framework |
| **C#** | 10+ | Application language |
| **Entity Framework Core** | 6+ | ORM with SQL Server provider |
| **ASP.NET Identity** | 6+ | User authentication and password hashing |
| **SQL Server / LocalDB** | — | Relational database |
| **Bootstrap** | 5 | Responsive UI components |
| **Razor Views** | — | Server-side HTML rendering |
| **Repository Pattern** | — | Decoupled data access layer |

## Getting Started

### Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) or later
- [SQL Server](https://www.microsoft.com/en-gb/sql-server/sql-server-downloads) or SQL Server Express / LocalDB
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or VS Code with C# extension

### Setup

**1. Clone the repository**
```bash
git clone https://github.com/NinjaHattori776/cyberhash-ecommerce.git
cd cyberhash-ecommerce
```

**2. Configure the database connection**

Update `Project/appsettings.json` with your SQL Server connection string:
```json
{
  "ConnectionStrings": {
    "ShopDbContextConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ShopDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

**3. Apply database migrations**
```bash
cd Project
dotnet ef database update
```

**4. Run the application**
```bash
dotnet run
```

Navigate to `https://localhost:5001` (or the port shown in the console).

### Running in Visual Studio

Open `CyberHash.sln`, set `Project` as the startup project and press **F5**.

## Pages

| URL | Page | Auth Required |
|-----|------|:-------------:|
| `/` | Home — hero banner + trending products | No |
| `/Products/Shop` | Full product catalogue | No |
| `/Products/Detail/{id}` | Individual product detail | No |
| `/ShoppingCart` | Cart with items and totals | No |
| `/Identity/Account/Register` | New user registration | No |
| `/Identity/Account/Login` | Login | No |
| `/Orders/Checkout` | Shipping address form | **Yes** |
| `/Orders/CheckoutComplete` | Order confirmed | **Yes** |
| `/Contact` | Contact form | No |

## Security Considerations

- All database queries use EF Core parameterised queries — **SQL injection protection** built in
- Passwords hashed via ASP.NET Identity (PBKDF2 with HMAC-SHA256)
- HTTPS enforced in production (`UseHttpsRedirection`, `UseHsts`)
- `[Authorize]` attribute on `OrdersController` prevents unauthenticated checkout
- Input validation on all form fields via model binding

Full security analysis is documented in the [project report](docs/project-report.pdf).

## Documentation

The full technical report covering design process, paper prototyping, wireframes, feature development, testing evaluation and security considerations is available in [`docs/project-report.pdf`](docs/project-report.pdf).

## Author

**Hashir Tariq** — Software Engineering / Cybersecurity
