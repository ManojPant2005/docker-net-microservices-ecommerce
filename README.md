# 🐳 EcomLite - Dockerized .NET 10 Microservices

> A hands-on, production-ready e-commerce microservices project built from scratch in 30 days. Zero theory, 100% Docker.

[[.NET](https://img.shields.io/badge/.NET-10.0_LTS-512BD4?style=flat-square)](https://dotnet.microsoft.com/)
[[Docker](https://img.shields.io/badge/Docker-Compose-2496ED?style=flat-square)](https://www.docker.com/)
[[License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=flat-square)](./LICENSE)
[[Architecture](https://img.shields.io/badge/Arch-Microservices-brightgreen?style=flat-square)](#architecture)

**One command to run everything:**
```bash
docker-compose up --build
```

---

### 🎯 What is this project?
I am Manoj, .NET Developer. I knew Web API but wanted to **master Docker & Microservices hands-on**. This repo is my 30-day journey building a real e-commerce system where every service runs in its own Docker container.

**Live on:** `http://localhost:4200` (Angular) -> `http://localhost:7000` (YARP Gateway) -> Microservices

### 🧱 Tech Stack We Cover

**Backend:** .NET 10 Web API (LTS), CQRS Pattern, EF Core 10, YARP API Gateway
**Frontend:** Angular 18 + Nginx in Docker
**Databases (All in Docker):** PostgreSQL (Product Service), SQLite (Order Service - file DB), SQL Server (optional prod), Redis (Cache)
**Messaging:** RabbitMQ for async OrderCreated events
**DevOps:** Docker, Dockerfile (multi-stage), Docker Compose, Volumes, Networks, Healthchecks

### 🗺️ 30-Day Roadmap (Locked)

**Phase 1 (Day 1-5):** Docker Basics - Dockerfile, Image vs Container, SQL Server in Docker, Volumes, Networks, docker-compose
**Phase 2 (Day 6-12):** 2 Microservices - Product & Order, PostgreSQL in Docker, Inter-service HTTP, Env Variables
**Phase 3 (Day 13-18):** 3rd DB - SQLite, Comparison: SQL Server vs PostgreSQL vs SQLite, EF Migrations in Docker, Seeding
**Phase 4 (Day 19-23):** Angular Client in Docker, Multi-stage build, Nginx, CORS fix in Docker network
**Phase 5 (Day 24-27):** YARP API Gateway, Redis Cache, RabbitMQ Async Communication, Logging
**Phase 6 (Day 28-30):** Image Optimization (Alpine), .dockerignore, Production Ready, GitHub Public Release

### 📁 Project Structure

```
/EcomLite-Microservices
├── src/
│   ├── ProductService/      -> .NET 10 API + PostgreSQL
│   ├── OrderService/        -> .NET 10 API + SQLite
│   ├── ApiGateway/          -> YARP Gateway
│   └── WebClient/           -> Angular
├── docs/
│   ├── ARCHITECTURE.md
│   └── GETTING_STARTED.md
├── docker-compose.yml
├── README.md
└── LICENSE
```

### 🚀 Quick Start
See [GETTING_STARTED.md](./docs/GETTING_STARTED.md) for Day 1 setup.

### 📖 Architecture
See [ARCHITECTURE.md](./docs/ARCHITECTURE.md) for deep dive.

### 👨‍💻 Author
**Manoj** - .NET Developer | Learning Docker & Microservices
Built for recruiters to show hands-on Docker skills, not just theory.

---
*Day 1 of 30 - Started: Dec 2025 | Stack: .NET 10 LTS*
