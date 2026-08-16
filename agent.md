# Agent Instructions & Project Context (`agent.md`)

## 1. Project Overview
This repository (`Velox.Api`) is an educational hands-on environment for studying high-load API performance optimizations in **.NET 9 (ASP.NET Core)**. Topics of study include:
- Response caching & ASP.NET Core Output Caching (`UseOutputCache`).
- Direct pre-serialized UTF-8 byte responses vs reflection-based JSON serialization.
- Compile-time JSON source generation (`System.Text.Json` source generators).
- Database access performance via EF Core and SQL Server.
- Load testing and throughput benchmarking with `k6`.

---

## 2. Core Guardrails for AI Agents

> [!IMPORTANT]
> **Strict Rule: Write Code ONLY When Explicitly Asked**
> AI agents must NEVER write code, edit files, or execute mutating repository changes UNLESS the user explicitly and unambiguously asks to write/modify code. For questions, analysis, planning, or guidance, provide text explanations, diagrams, or recommendations without making code changes.

1. **Explicit Prompt Required to Write Code**: Do not create, edit, delete, or refactor code/files unless the user explicitly requests it.
2. **Benchmarking Required**: Any code change aimed at performance optimization **must** be benchmarked before and after implementation using the k6 load test script (`tests/load/load_test.js`).
3. **Preserve API Contracts**: Endpoints must maintain identical JSON property names, HTTP status codes, and payload structures.
4. **No Unrelated Dependencies**: Avoid adding unnecessary external packages. Utilize built-in .NET 9 features (`System.Text.Json`, `Microsoft.AspNetCore.OutputCaching`).

---

## 3. Technology Stack & Key Packages

- **Runtime**: .NET 9 (`net9.0`)
- **Web API**: ASP.NET Core Controllers & Minimal APIs
- **ORM / Database**: Entity Framework Core 9 (`Microsoft.EntityFrameworkCore.SqlServer`)
- **JSON Handling**: `System.Text.Json`
- **Benchmarking**: `k6` load testing tool
- **Infrastructure**: Docker & Docker Compose (`compose.yaml`)

---

## 4. Key Directory Structure

```
├── Program.cs                # Entry point, DI container, output cache policies, middleware
├── Context/                  # EF Core DbContext interfaces and implementations
├── Controllers/              # MVC Controllers (MemoryController, DatabaseController)
├── Endpoints/                # Minimal API endpoints (e.g. raw byte pre-serialized endpoints)
├── Services/                 # Services for DB and in-memory data processing
├── Data/                     # Static dataset (Items.json)
└── tests/
    └── load/                 # k6 load testing scripts (load_test.js)
```

---

## 5. Verification Commands

Run the following commands to verify code changes and measure performance:

### Build & Unit Tests
```bash
dotnet build
dotnet test
```

### Run Infrastructure
```bash
docker compose up --build
```

### Run Load Tests (k6)
```bash
k6 run tests/load/load_test.js
```
