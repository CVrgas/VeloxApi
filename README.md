# ⚡ Velox API

Hey! 👋 This is my personal sandbox project for exploring, testing, and understanding how to optimize Web API performance in **.NET 9 (ASP.NET Core)**.

I built this project because I wanted to move beyond theory and actually measure how different architectural choices and micro-optimizations perform when put under real load.

---

## 🔬 What I'm studying & experimenting with

In this repo, I'm benchmarking different API optimization techniques side-by-side:

* **Output Caching:** Exploring ASP.NET Core's `UseOutputCache` to skip unnecessary processing.
* **JSON Serialization:** Comparing standard reflection-based JSON against compile-time JSON source generators (`System.Text.Json`).
* **Pre-serialized UTF-8 Bytes:** Testing raw pre-computed byte responses to save CPU cycles on hot paths.
* **Database vs. In-Memory:** Benchmarking EF Core 9 + SQL Server 2022 against direct in-memory data processing.
* **Load Testing:** Stress testing endpoints with **k6** to measure latency, throughput (RPS), and system limits.

---

## 🛠️ Stack & Tools

* **Framework:** .NET 9 (`ASP.NET Core Web API`)
* **Database:** SQL Server 2022 (running in Docker)
* **ORM:** Entity Framework Core 9
* **Benchmarking:** k6
* **Environment:** Docker & Docker Compose

---

## 🚀 How to Run It

### Running with Docker Compose (Recommended)

To spin up both the API and the SQL Server container:

```bash
docker compose up --build
```

The API will be available at:
* HTTP: `http://localhost:8080`
* HTTPS: `https://localhost:8081`

### Running locally via .NET CLI

If you want to run it directly:

```bash
dotnet run
```

---

## 🧪 Running Load Tests

To run my k6 load tests and see how the endpoints hold up under pressure:

```bash
k6 run tests/load/load_test.js
```

---

## 📁 Repository Structure

```text
├── Program.cs          # API setup, middleware, and caching configuration
├── Controllers/        # MVC Controllers (Database & Memory endpoints)
├── Endpoints/          # Minimal API endpoints (e.g., raw UTF-8 byte responses)
├── Services/           # SQL Server and in-memory data services
├── Context/            # EF Core DbContext setup
├── Data/               # Seed dataset (Items.json)
└── tests/load/         # k6 benchmark scripts
```
