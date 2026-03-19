# Pricing & Promotion Execution Engine

A robust, N-Tier E-Commerce backend built with **ASP.NET Core 10 Web API**. This engine powers dynamic pricing calculations, promotion applications, complex inventory management, and secure order processing.

---

## 🚀 Key Features

*   **Dynamic Rule Engine:** Flexibly calculate real-time prices by evaluating multi-layered logic conditions (e.g., "Category = Electronics AND Stock < 50 => Add 10% Surge Pricing").
*   **Tiered Promotions System:** Apply time-bound promotions and stackable discounts efficiently without hardcoding logic, evaluated seamlessly during checkout.
*   **Advanced Authentication:** JWT Bearer authentication system integrated with short-lived access tokens, paired with long-lived rotating **Refresh Tokens** stored securely in a MySQL database.
*   **Role-Based Access Control (RBAC):** Distinct roles (`Admin`, `Client`) enforcing granular access across endpoints.
*   **N-Tier Architecture Structure:** Perfect separation of concerns strictly isolated into three primary layers: Presentation Layer (PL), Business Logic Layer (BLL), and Data Access Layer (DAL).
*   **Generic Repository Pattern:** Tight abstraction of Entity Framework Core via `IGenericRepository<T>` mapped alongside bespoke implementation repositories (`IProductRepository`, `IPromotionRepository`), abstracting all LINQ logic out of the services layer.
*   **Soft Deletion Protocol:** Implemeted a deeply integrated reflection-based Soft Delete mechanism cascading through the Database schemas.

## 🛠 Tech Stack

*   **Framework:** .NET 10 / C# 13
*   **Web Framework:** ASP.NET Core Web API
*   **ORM:** Entity Framework Core (EF Core)
*   **Database:** MySQL (Powered by Pomelo.EntityFrameworkCore.MySql)
*   **Security:** Microsoft.AspNetCore.Identity + JWT
*   **Design Patterns:** N-Tier Architecture, Generic Repository Pattern, Dependency Injection

---

## 🏗 Architecture Layout

This solution is divided structurally for high decoupling and scalability:

*   **PL (Presentation Layer):** Exposes RESTful API Controllers. Manages routing, endpoint authorization attributes, JWT extraction, and configuration.
*   **BLL (Business Logic Layer):** Contains all core proprietary business logic. Calculates dynamic pricing arrays, mitigates inventory thresholds, processes orders, and builds ViewModel Data Transfer Objects (DTOs). Relies purely on decoupled `IRepository` interfaces.
*   **DAL (Data Access Layer):** Owns the DbContext, Code-First Domain Models, and handles all raw database CRUD interaction via the Repository Pattern Implementation.

## ⚙️ Getting Started

### 1. Prerequisites
- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [MySQL Server](https://dev.mysql.com/downloads/mysql/)

### 2. Configure Database
Update the `ConnectionStrings:db` property located inside `PL/appsettings.json` and `PL/appsettings.Development.json` with your MySQL root credentials.

```json
"ConnectionStrings": {
  "db": "server=localhost;database=ecommerceengine;user=root;password=yourpassword;port=3306"
}
```

### 3. Run EF Core Migrations
Construct the database structure:
```bash
dotnet ef database update -p "DAL\DAL.csproj" -s "PL\PL.csproj"
```

### 4. Run the Engine
```bash
dotnet run --project PL
```
Access the Swagger Dashboard via `https://localhost:7157/swagger`.

---

## 📝 API Endpoints Summary

### Auth
*   `POST /api/auth/login` - Generates JWT + Refresh Tokens.
*   `POST /api/auth/refresh-token` - Exchanges an expired JWT securely.

### Products & Pricing
*   `GET /api/products` - Filter products via `category`, `minPrice`, `maxPrice`. Unauthenticated dynamic pricing injection.
*   `GET /api/products/{id}/pricing-logs` - Fetches detailed database logs of which business rules triggered custom pricing mutations.

### Orders
*   `POST /api/orders` - Processes carts dynamically, adjusting `Stock` inventories through the generic repository and writing the final transaction.

### Control Panel (Admin Only)
*   `POST /api/promotions` - Define new conditional discounts.
*   `POST /api/pricing-rules` - Formulate algorithmic surge pricing metrics.
