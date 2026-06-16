# 🍳 FlavorAnalytics

FlavorAnalytics is a full-stack recipe management and dynamic scaling application built on **.NET 10** and **Blazor**. The project's name is a tongue-in-cheek blend of culinary utility and engineering nerdiness, serving as a hands-on canvas for a deliberate, self-driven deep dive into modern software patterns.

Rather than relying on framework "magic" or heavy ORM abstractions, this application explicitly uses **Clean Architecture**, decoupled application workflows, and raw, high-performance data access through **Dapper**.

---

## 🎯 Project Motivation & Learning Goals

This repository was born out of a desire to step outside of legacy enterprise boundaries, adopt the latest evolution of the Microsoft stack, and build a modern playground from the ground up. 

The project was engineered to satisfy four specific objectives:
1. **Mastering Clean Architecture:** To deeply understand and enforce strict, unidirectional separation of concerns, ensuring core business logic remains entirely insulated from infrastructure and UI choices.
2. **Blazor & .NET 10 Refresh:** To step forward from a standard .NET 8 environment into .NET 10, while simultaneously re-engaging with Blazor to build a responsive, component-driven web application.
3. **Explicit Database Mastery:** To completely avoid the cumbersome overhead and hidden crutches of heavy ORMs like Entity Framework, retaining absolute creative control over database design, schema separation, and query optimization.
4. **Cloud Footprint Testing:** To deploy a complete full-stack application into a live Microsoft Azure environment using automated cloud database and web app hosting.

---

## 🏗️ Architectural Overview

The solution strictly adheres to the principles of Clean Architecture, ensuring that all source code dependencies point inward toward the core domain layers.

```
FlavorAnalytics/
├── FlavorAnalytics.Domain         # Core Enterprise Primitives & Domain Entities
├── FlavorAnalytics.Application    # Decoupled Business Use Cases & Unit Scaling Logic
├── FlavorAnalytics.Infrastructure # Data Access (Dapper), Azure Blob Storage, & Resilience
├── FlavorAnalytics.Api            # ASP.NET Core REST API Boundaries & Controllers
└── FlavorAnalytics.Web            # Frontend Client Dashboard (Blazor Web App)
```

---

## 💎 The Engineering "Why" Behind Key Design Decisions

### 1. Dapper Over Entity Framework (Retaining Creative Control)
I've never been a fan of Entity Framework and the way it abstracts away the data layer until developers lose sight of the actual SQL running under the hood. To showcase an authentic understanding of relational mechanics, data manipulation in FlavorAnalytics is entirely explicit. 

Using **Dapper** along with native `SqlConnection` orchestration allows for tight control over query execution, highly optimized multi-mapping joins, and explicit transaction management. All database assets are neatly sandboxed inside a custom, isolated `FA` data schema.

### 2. Cloud Resilience by Necessity (Fighting Azure Cold Starts)
Deploying FlavorAnalytics to a free-tier **Azure SQL Database** introduced a classic, real-world cloud constraint: the database automatically goes to sleep during periods of inactivity. This creates grueling, multi-second latency spikes when a user triggers a request and forces the database to wake up.

To prevent these infrastructure cold starts from throwing generic transient timeouts and crashing the web application, resilience was baked directly into the data tier. Database commands are wrapped inside a custom asynchronous `RetryHelper` processing block, allowing the system to gracefully absorb latency spikes and preserve transaction boundaries without dropping user requests.

### 3. Intelligent Unit Scaling (Real Business Logic)
Instead of simply multiplying ingredient fractions by a scalar value (which results in messy, unreadable kitchen measurements like "12 teaspoons"), the application implements a dedicated scaling matrix. It evaluates quantities during scaling adjustments and dynamically normalizes units to their closest operational operational "best fit" (e.g., automatically converting teaspoons up to tablespoons or cups).

---

## 🖥️ Local Environment Setup

### Prerequisites
* **.NET 10 SDK**
* **SQL Server** (LocalDB, Express, or a Dockerized Instance)

### 1. Database Initialization
The application runs under a custom database schema (`FA`). Create a local SQL database named `FlavorAnalytics` and execute the initializing DDL scripts found inside the `/database` directory to generate the required tables, indexes, and primary/foreign key relationships.

### 2. Manage Local Secret Configuration
The API leverages the .NET User Secrets Manager to isolate machine-specific configurations and protect infrastructure details. Open your terminal at the `FlavorAnalytics.Api` directory and set up your local database and blob storage connection blocks:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=FlavorAnalytics;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet user-secrets set "AzureStorage:ConnectionString" "UseDevelopmentStorage=true"
dotnet user-secrets set "AzureStorage:ContainerName" "recipe-images"
```

### 3. Execution
Run both the Web frontend and API backend projects simultaneously using the root solution file configuration:

```bash
dotnet run --project "Flavor Analytics.slnx"
```