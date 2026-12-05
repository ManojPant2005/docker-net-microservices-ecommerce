# EcomLite — Dockerized .NET 10 Microservices

A production-oriented e-commerce microservices project built incrementally over 30 days. Every service runs in its own Docker container; the full stack starts with a single command.

```bash
docker-compose up --build
```

---

## Overview

EcomLite demonstrates how to build, containerize, and orchestrate a multi-service .NET application end to end. It is a practical reference for developers who want to move beyond tutorials and see Docker, microservices, databases, caching, and async messaging working together in one runnable system.

| Item | Detail |
|---|---|
| Architecture | Microservices |
| Backend runtime | .NET 10 (LTS) |
| Frontend | Angular 18 + Nginx |
| Orchestration | Docker Compose |
| Entry point | `http://localhost:4200` (Angular) → `http://localhost:7000` (YARP Gateway) → services |
| Status | Active development (30-day build) |

---

## Tech Stack

| Layer | Technology | Purpose |
|---|---|---|
| API | .NET 10 Web API, CQRS | Service endpoints and domain logic |
| Data access | EF Core 10 | ORM and migrations |
| Gateway | YARP | Reverse proxy and routing |
| Frontend | Angular 18, Nginx | Client application, served in Docker |
| Product DB | PostgreSQL | Relational store for Product Service |
| Order DB | SQLite | File-based store for Order Service |
| Cache | Redis | Read-through caching |
| Messaging | RabbitMQ | Async `OrderCreated` events |
| DevOps | Docker, Docker Compose, multi-stage builds, volumes, networks, healthchecks | Build, run, and orchestrate |

---

## Services

| Service | Directory | Database | Responsibility |
|---|---|---|---|
| Product Service | `src/ProductService` | PostgreSQL | Product catalog and inventory |
| Order Service | `src/OrderService` | SQLite | Order creation and lifecycle |
| API Gateway | `src/ApiGateway` | — | Single entry point, routing via YARP |
| Web Client | `src/WebClient` | — | Angular UI served through Nginx |

---

## Project Structure

```
/EcomLite-Microservices
├── src/
│   ├── ProductService/      # .NET 10 API + PostgreSQL
│   ├── OrderService/        # .NET 10 API + SQLite
│   ├── ApiGateway/          # YARP Gateway
│   └── WebClient/           # Angular
├── docs/
│   ├── ARCHITECTURE.md
│   └── GETTING_STARTED.md
├── docker-compose.yml
├── README.md
└── LICENSE
```

---

## 30-Day Roadmap

| Phase | Days | Focus | Key Topics |
|---|---|---|---|
| 1 | 1–5 | Docker fundamentals | Dockerfile, images vs containers, SQL Server in Docker, volumes, networks, Compose |
| 2 | 6–12 | First two microservices | Product & Order services, PostgreSQL in Docker, inter-service HTTP, environment variables |
| 3 | 13–18 | Third database | SQLite, SQL Server vs PostgreSQL vs SQLite, EF migrations in Docker, seeding |
| 4 | 19–23 | Angular in Docker | Multi-stage build, Nginx, CORS within the Docker network |
| 5 | 24–27 | Gateway and async | YARP, Redis cache, RabbitMQ, logging |
| 6 | 28–30 | Production readiness | Alpine image optimization, `.dockerignore`, hardening, public release |

---

## Quick Start

1. Ensure Docker and Docker Compose are installed.
2. Clone the repository and run:

```bash
docker-compose up --build
```

3. Open `http://localhost:4200` in a browser.

For a step-by-step Day 1 setup, see [docs/GETTING_STARTED.md](./docs/GETTING_STARTED.md).

---

## Documentation

| Document | Contents |
|---|---|
| [GETTING_STARTED.md](./docs/GETTING_STARTED.md) | Environment setup and first run |
| [ARCHITECTURE.md](./docs/ARCHITECTURE.md) | Service design, data flow, and infrastructure decisions |

---

## Author

**Manoj** — .NET Developer

This project is a hands-on demonstration of Docker and microservices skills, built to be inspected, run, and extended.

---

*Started: December 2025 · Stack: .NET 10 LTS · License: MIT*
