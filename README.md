<div align="center">

# ASP.NET MVC CRUD

**Product catalog CRUD built with ASP.NET Core MVC: a study case on MVC fundamentals done properly.**

[![Last commit](https://img.shields.io/github/last-commit/jvitorsoaress/aspnet-mvc-app)](https://github.com/jvitorsoaress/aspnet-mvc-app/commits/main)
![Status](https://img.shields.io/badge/status-in%20development-yellow)

![.NET](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-12-239120?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-8-512BD4?logo=dotnet&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-3-003B57?logo=sqlite&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)

</div>

---

## Overview

**Goal**: practice the core of ASP.NET Core MVC (controllers, Razor views, model binding, validation and EF Core persistence) on a small but non-trivial domain.

**Domain**: a product catalog with two entities in a one-to-many relation: a `Category` has many `Products`. That is enough to cover foreign key dropdowns, uniqueness rules, decimal precision and delete restrictions.

**Out of scope**: authentication, a public API and multi-project architectures. This is intentionally a single MVC project.

---

## Features

- [x] Domain entities: `Categoria` and `Produto` (with `Status` enum)
- [ ] EF Core with SQLite, migrations and seed data
- [ ] Full CRUD for categories and products using ViewModels
- [ ] Server and client-side validation, antiforgery tokens, Post-Redirect-Get
- [ ] Business rules: unique SKU, no deleting a category that still has products, optimistic concurrency
- [ ] Paging, search and sorting on the product list

---

## Design Decisions

| Decision | Reason | Trade-off |
|---|---|---|
| Single MVC project | A CRUD does not justify Clean Architecture layers | Less structure if the domain grows |
| `DbContext` injected directly, no generic repository | EF Core already acts as Unit of Work and repository | Controllers depend on EF Core |
| ViewModels instead of binding entities | Prevents over-posting; views get exactly what they need | Manual mapping code |
| SQLite | Clone and run with no database server | Not representative of production databases |

---

## Project Structure

```text
.
├── Controllers/    # MVC controllers
├── Entities/       # Domain entities persisted by EF Core
├── Models/         # ViewModels used by the views
├── Views/          # Razor views
├── wwwroot/        # Static files (CSS, JS, Bootstrap)
└── Program.cs      # Service registration and request pipeline
```

---

## Getting Started

### Prerequisites

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)

### Running

```bash
git clone https://github.com/jvitorsoaress/aspnet-mvc-app.git
cd aspnet-mvc-app
dotnet restore
dotnet run
```

The app runs at `http://localhost:5052` (or `https://localhost:7165` with the `https` profile).

> Once EF Core is configured, `dotnet ef database update` will create the local SQLite database before the first run.

---

## Roadmap

1. EF Core + SQLite, migrations and seed
2. Full CRUD with ViewModels, validation, PRG and antiforgery
3. Business rules and error handling (uniqueness, restricted delete, concurrency)
4. Paging, search and sorting
5. Screenshots and final README review

---

## Author

**João Vitor Soares**

[![GitHub](https://img.shields.io/badge/GitHub-181717?logo=github&logoColor=white)](https://github.com/jvitorsoaress)
