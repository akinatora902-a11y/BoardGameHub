# 🎲 Project Name: BoardGameHub

## 📋 Table of Contents

- [About the Project](#-about-the-project)
- [Technologies Used](#-technologies-used)
- [Prerequisites](#-prerequisites)
- [Getting Started](#-getting-started)
- [Project Structure](#-project-structure)
- [Features](#-features)
- [Usage](#-usage)
- [Database Setup](#-database-setup)
- [Configuration](#-configuration)
- [Unit Tests](#-unit-tests)
- [Contributing](#-contributing)
- [License](#-license)
- [Contact](#-contact)

---

## 📖 About the Project

BoardGameHub is a web platform for board game fans and board game shops. Shop owners publish tournaments, players browse the shops and register for the tournaments, and an administrator keeps the platform in order.

The idea:

1. A shop owner registers, creates a shop and waits for the administrator to approve it.
2. When the shop is approved, the owner adds tournaments for a chosen game.
3. Players browse the approved shops, open the tournaments of a shop and join them. The tournaments they joined are listed in **My tournaments**.
4. The administrator approves shops and manages the catalogue of games and categories.

This is the course project for **SoftUni ASP.NET Advanced**.

---

## 🛠 Technologies Used

- ASP.NET Core MVC (.NET 8)
- Entity Framework Core 8 (Code First, migrations) with SQL Server (LocalDB)
- ASP.NET Core Identity (authentication and roles)
- MVC Areas (`Admin`, `Shop`, `Identity`)
- Razor views with layout, partial views and sections
- AutoMapper (entity ↔ DTO ↔ ViewModel)
- Bootstrap for responsive design and custom dark CSS
- JavaScript (fetch/AJAX) for shop search and tournament registration
- jQuery Validation (client-side validation) and Data Annotations (server-side validation)
- Dependency Injection with a service layer built on interfaces
- NUnit and the EF Core InMemory provider for unit tests

---

## ✅ Prerequisites

Make sure you have the following installed before running the project:

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)
- [SQL Server](https://www.microsoft.com/sql-server) or SQL Server LocalDB (installed with Visual Studio)
- [Git](https://git-scm.com/)

---

## 🚀 Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/your-username/BoardGameHub.git
cd BoardGameHub
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Apply database migrations

```bash
dotnet ef database update --project BoardGameHub.Data --startup-project BoardGameHub
```

### 4. Run the application

```bash
dotnet run --project BoardGameHub
```

The app will be available at `https://localhost:7071`.

---

## 📁 Project Structure

```
BoardGameHub/
├── BoardGameHub.Common/            # Shared constants
│   ├── RoleNames.cs                #   Administrator, User, Shop
│   ├── Entity/                     #   Entity validation constants
│   └── Application/                #   Application constants
├── BoardGameHub.Core/              # Business logic
│   ├── Contracts/                  #   IShopServices, ITournamentServices,
│   │                               #   IGameServices, IAdminServices
│   ├── Services/                   #   Service implementations
│   ├── DTOs/                       #   Request / response DTOs, PagedResponse
│   ├── Extensions/                 #   ToPagedAsync (pagination)
│   └── Mapping/                    #   Core AutoMapper profiles
├── BoardGameHub.Data/              # Data access
│   ├── Models/                     #   Shop, Game, Category, Tournament,
│   │                               #   TournamentRegistration
│   ├── Configurations/             #   Entity configurations and seed data
│   ├── Migrations/                 #   EF Core migrations
│   └── BoardGameHubDbContext.cs
├── BoardGameHub/                   # Web (MVC) project
│   ├── Areas/
│   │   ├── Admin/                  #   Shop approval, games management
│   │   ├── Shop/                   #   Shops and tournaments management
│   │   └── Identity/               #   Login, register, etc.
│   ├── Controllers/                #   Home, Tournament and Api/ controllers
│   ├── ViewModel/                  #   ViewModels
│   ├── Mapping/                    #   Web AutoMapper profiles
│   ├── Views/Shared/               #   Layout and partial views (Pager, Search)
│   ├── Extensions/                 #   Service registration and seeding
│   ├── wwwroot/                    #   CSS, JS, images
│   └── Program.cs
└── BoardGameHub_Test/              # NUnit unit tests
```

---

## ✨ Features

- [x] Registration and login with ASP.NET Core Identity; the user chooses **User** or **Shop** on registration
- [x] Shops: list with **pagination**, AJAX **search**, details, create, edit, delete
- [x] Shop approval workflow (the administrator approves new shops)
- [x] Tournaments: create and delete by the owner of an approved shop
- [x] Tournament registration with a participant limit ("Registration closed" when full)
- [x] "My tournaments" page with the option to leave a tournament
- [x] Games and categories managed by the administrator (paged list, create)
- [x] Validation:
  - Server-side: Data Annotations and `ModelState`
  - Client-side: jQuery Validation (`_ValidationScriptsPartial`)
  - Validation limits are kept in constants in `BoardGameHub.Common`
- [x] Security: roles, ownership checks in the services, anti-forgery tokens (CSRF), Razor output encoding (XSS)
- [x] Custom **404** and **500** error pages
- [x] Seed data: roles, test accounts, categories, games, tournaments and 29 sample shops
- [x] Responsive dark UI built with Bootstrap
- [x] Unit tests for the service layer

---

## 💻 Usage

### Test accounts

The roles and the accounts below are created automatically when the application starts.

| Role          | Email           | Password |
|---------------|-----------------|----------|
| Administrator | `main@abv.bg`   | `123456` |
| Shop          | `shop@abv.bg`   | `123456` |
| User          | `user@abv.bg`   | `123456` |

Newly registered users can only choose the **User** or **Shop** role. The Administrator role cannot be chosen on registration.

> The relaxed password policy for the demo accounts is configured in `appsettings.Development.json` and applies in the Development environment only.

### Permissions

| Action                                           | User | Shop (owner) | Administrator |
|--------------------------------------------------|:----:|:------------:|:-------------:|
| View approved shops and shop details             |  ✅  |      ✅      |      ✅       |
| Search shops                                     |  ✅  |      ✅      |      ✅       |
| Join / leave tournaments, "My tournaments"       |  ✅  |      ✅      |      ✅       |
| Create a shop                                    |  ❌  |      ✅      |      ✅       |
| Edit own shop                                    |  ❌  |      ✅      |      ✅       |
| Create / delete tournaments of own approved shop |  ❌  |      ✅      |      ✅       |
| Approve shops                                    |  ❌  |      ❌      |      ✅       |
| Create games and categories                      |  ❌  |      ❌      |      ✅       |
| Delete any shop                                  |  ❌  |      ❌      |      ✅       |

A Shop user can manage only the shops and tournaments they own. This is checked in the service layer, not only in the UI.

### Suggested walkthrough

1. Log in as `shop@abv.bg` and create a shop. It is not visible to players until it is approved.
2. Log in as `main@abv.bg`, open the administrator panel and approve the shop. Add a game or a category if needed.
3. Log in as the shop owner again, open the approved shop and add a tournament.
4. Log in as `user@abv.bg`, open the shop, join the tournament and check **My tournaments**.

---

## 🗄 Database Setup

The project uses SQL Server. The migrations are in `BoardGameHub.Data`, and the web project is the startup project.

**Using the .NET CLI** (run from the solution folder):

```bash
dotnet ef database update --project BoardGameHub.Data --startup-project BoardGameHub
```

**Using the Visual Studio Package Manager Console:**

- Default project: `BoardGameHub.Data`
- Startup project: `BoardGameHub`

```
Update-Database
```

The database and the seed data are created automatically. To start from scratch, run `Drop-Database` and then `Update-Database`.

---

## ⚙ Configuration

Connection string in `BoardGameHub/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=BoardGameHub;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

If you use a full SQL Server instance, change `Server=` to your server name. No other environment variables are required for local testing.

---

## 🧪 Unit Tests

The tests use **NUnit** and the EF Core **InMemory** provider, so no database is needed.

```bash
dotnet test
```

They cover the service layer: all public methods of `TournamentServices`, `ShopServices`, `GameServices` and `AdminServices`, including pagination, ownership checks, id validation, error paths and the participant limit.

To measure the coverage:

```bash
dotnet test --collect:"XPlat Code Coverage"
```

**Service layer coverage: XX%**

---

## 🤝 Contributing

This is a course project and is not open for contributions at the moment.

---

## 📄 License

This project was created for educational purposes.

---

## 📬 Contact

- **Author:** `<Aleksander Petrov>`
- **GitHub:** [`<akinatora902-a11y>`](https://github.com/akinatora902-a11y)
- **Email:** `<akinatora902@gmail.com>`
