<div align="center">

# 🏪 DukaanEase IMS 2.0

### Scan. Sell. Scale.

A next-generation, web-based Inventory Management System designed for small and medium-sized retail businesses. DukaanEase IMS 2.0 is a complete architectural evolution of a previous Django-based inventory platform, rebuilt from the ground up to demonstrate scalable software design, enterprise architecture patterns, and modern inventory workflows.

The platform combines real-time point-of-sale operations, QR-driven automation, analytics, and role-based access control into a unified retail management ecosystem.

![C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=csharp&logoColor=white)
![ASP.NET MVC](https://img.shields.io/badge/ASP.NET_MVC-5C2D91?style=for-the-badge&logo=.net&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Entity Framework](https://img.shields.io/badge/Entity_Framework_6-512BD4?style=for-the-badge)
![Bootstrap](https://img.shields.io/badge/Bootstrap_5-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)

</div>

---

# Overview

DukaanEase IMS 2.0 is an enterprise-oriented inventory management platform engineered to simplify retail operations through automation and data-driven workflows.

Unlike traditional CRUD-based inventory systems, the platform introduces:

- Hybrid POS scanning.
- QR-powered business workflows.
- Multi-layered software architecture.
- Real-time analytics.
- Supplier and procurement management.
- Automated reporting pipelines.

The system was designed with a strong emphasis on scalability, maintainability, and separation of concerns.

---

# Core Features

## 🛒 Hybrid Point-of-Sale System

The POS module supports both modern and traditional retail workflows.

### Supported Input Methods

✅ Browser-based webcam scanning via **Html5-QRCode.js**

✅ USB barcode scanner integration

### Supported Formats

- Standard manufacturer barcodes (UPC / EAN)
- System-generated QR codes

USB scanners are handled as keyboard emulators, enabling seamless compatibility without additional drivers.

---

## 🔳 QR Ecosystem

DukaanEase introduces a unified QR ecosystem that eliminates repetitive manual workflows across multiple business processes.

### Supported QR Flows

- POS checkout
- Mobile product lookup
- Inventory restocking
- Digital receipts

Each QR code stores a lightweight routing URL, allowing users to access product details or inventory actions directly from a mobile device.

Examples:

```text
/Products/Details/10
/Inventory/Restock/25
/Sales/Receipt/104
```

---

## 📊 Analytics Dashboard

The dashboard provides real-time operational insights using Chart.js visualizations.

### KPI Metrics

- Today's Sales
- Monthly Revenue
- Estimated Profit
- Total Asset Value

### Visual Analytics

- Sales trend analysis (7-day / 30-day)
- Top-selling products
- Sales by category

### Alerts & Monitoring

- Critical stock alerts
- Low inventory notifications
- Recent sales activity

---

## 🔐 Authentication & Access Control

The platform implements a custom authentication layer optimized for internal business environments.

### Security Features

- Cookie-based authentication
- PBKDF2 password hashing
- Role-based authorization
- Session management

### User Roles

#### Admin

- Product management
- Supplier management
- Procurement workflows
- Analytics and reports
- User administration

#### Cashier

- Point-of-sale operations
- Customer checkout
- Receipt generation

---

## 📦 Procurement & Inventory Management

The procurement module tracks inventory from supplier purchase to stock arrival.

### Supported Workflows

- Supplier management
- Purchase order creation
- Purchase order tracking
- Inventory receiving
- Stock valuation

---

## 📑 Automated Reporting

The reporting subsystem uses **EPPlus** to generate Excel reports entirely on the server side.

Supported exports include:

- Sales reports
- Inventory valuation reports
- Supplier purchase reports

No Microsoft Office installation is required.

---

# Architecture

The project follows a strict four-layer architecture to enforce separation of concerns.

```text
┌───────────────────────────────┐
│ Presentation Layer            │
│ Razor • Bootstrap • jQuery    │
└──────────────┬────────────────┘
               │
               ▼
┌───────────────────────────────┐
│ Business Logic Layer          │
│ Controllers • Services        │
└──────────────┬────────────────┘
               │
               ▼
┌───────────────────────────────┐
│ Repository Layer              │
│ IRepository<T>                │
│ IProductRepository            │
└──────────────┬────────────────┘
               │
               ▼
┌───────────────────────────────┐
│ Data Access Layer             │
│ Entity Framework + SQL Server │
└───────────────────────────────┘
```

---

# Design Patterns

The system explicitly implements multiple software engineering patterns.

### MVC (Model-View-Controller)

Separates application logic, views, and data models.

### Repository Pattern

Provides an abstraction layer between controllers and the database.

```csharp
IRepository<T>
Repository<T>
IProductRepository
ICategoryRepository
```

### Factory Pattern

Used to centralize QR code generation through dedicated factory classes.

---

# Database Design

The platform currently manages approximately nine core entities:

- Users
- Categories
- Products
- Suppliers
- Customers
- PurchaseOrders
- PurchaseOrderItems
- Sales
- SaleItems

The schema is managed through Entity Framework migrations.

---

# Technology Stack

## Backend

- C#
- ASP.NET MVC
- Entity Framework 6

## Database

- SQL Server
- Entity Framework Migrations

## Frontend

- Razor Views (.cshtml)
- HTML5
- Bootstrap 5
- JavaScript
- jQuery

## Libraries & Integrations

- Html5-QRCode.js
- ZXing.Net
- Chart.js
- EPPlus

---

# Project Structure

```text
Presentation Layer
│
├── Razor Views
├── Bootstrap UI
├── JavaScript
│
Business Layer
│
├── Controllers
├── Services
│
Repository Layer
│
├── IRepository<T>
├── Repository<T>
├── Entity Repositories
│
Data Layer
│
├── SQL Server
└── Entity Framework
```

---

# Installation

Clone the repository:

```bash
git clone https://github.com/SyedAteebJilani/DukaanEase-IMS-2.0.git
```

Move into the project directory:

```bash
cd DukaanEase-IMS-2.0
```

Configure your SQL Server connection inside:

```text
appsettings.json
```

Build the project:

```bash
dotnet build
```

Apply Entity Framework migrations:

```bash
dotnet ef database update
```

Run the application:

```bash
dotnet run
```

---

# Screenshots

> Screenshots of the dashboard, POS scanner, inventory workflows, and analytics panels will be added soon.

---

# Repository

🔗 Repository Link:

https://github.com/SyedAteebJilani/DukaanEase-IMS-2.0

---

<div align="center">

### Built to explore enterprise software architecture, retail automation, and scalable inventory workflows.

</div>
