# 🏗️ Architecture - EcomLite Microservices

### High-Level Diagram

```
[ User Browser ]
      |
      v
[ Angular Client :4200 - Nginx Docker ]
      |
      v
[ YARP API Gateway :7000 - Single Entry Point ]
      |
      +-----> [ Product Service :5001 - .NET 10 API ]
      |              |
      |              +--> [ PostgreSQL :5432 - Docker Volume: pgdata ]
      |              +--> [ Redis :6379 - Cache ]
      |
      +-----> [ Order Service :5002 - .NET 10 API ]
                     |
                     +--> [ SQLite - File Volume: orderdata.db ]
                     +--> [ RabbitMQ :5672 - For Async Events ]
                     +--> HTTP call to Product Service (Check Stock)
```

### 1. Service Breakdown

**Service 1: Product Service (.NET 10 + PostgreSQL)**
- Responsibility: CRUD for Products, Categories
- DB: PostgreSQL - Why? Microservices should use different tech. Postgres is open-source, great for JSON, cheaper than SQL Server in cloud.
- Port: 5001
- Pattern: CQRS Lite (Commands/Queries separate folders)

**Service 2: Order Service (.NET 10 + SQLite)**
- Responsibility: Create Order, Get Orders
- DB: SQLite - Why? Super lightweight, file-based. Perfect to learn difference between Server DB (Postgres/SQL) vs File DB. For microservice that needs fast dev/test and low data.
- Port: 5002
- Communication: Calls Product Service via HTTP to check if product exists/stock. Later via RabbitMQ.

**Service 3: WebClient (Angular)**
- Responsibility: Simple UI to List Products, Create Order
- Docker: Multi-stage build - Node:20 to build, Nginx:alpine to serve
- Port: 4200

**Supporting Services:**

**4. API Gateway - YARP (Yet Another Reverse Proxy)**
- Why not Ocelot? YARP is Microsoft's new, faster, .NET 10 native. Better for resume.
- Responsibility: Single URL (7000) for frontend. Routes /api/products -> Product Service, /api/orders -> Order Service. Handles CORS, Auth later.

**5. Redis Cache**
- Use case: Product list is read-heavy. Cache it for 5 mins. Real-world analogy: Zomato doesn't fetch restaurant list from DB every time.

**6. RabbitMQ**
- Use case: When Order Created, send event `OrderCreatedEvent`. Product Service can listen and reduce stock async. No tight coupling.

### 2. Docker Concepts Used (Our Focus)

| Concept | Real Analogy | Where We Use |
| :--- | :--- | :--- |
| **Dockerfile** | Recipe Card | To make image of each .NET API |
| **Image** | Ready-to-cook pack | `product-service:1.0` |
| **Container** | Live lunchbox from pack | Running Product Service |
| **Volume** | Permanent Tiffin that doesn't get thrown | `pgdata` so DB data stays even if container dies |
| **Network** | Internal Society Intercom | `ecom-network` so services call each other by name `http://product-service:5001` |
| **docker-compose** | Society Manager | One file to start all 6 containers |
| **Multi-stage Build** | Cook in big kitchen, deliver in small box | Build Angular/.NET in SDK image, run in small ASP.NET/Nginx image |

### 3. Database Comparison - Core Learning

**SQL Server:** You know it. Heavy, full features, Windows-friendly, paid in cloud. Good for Enterprise monolith.
**PostgreSQL:** Open-source, lightweight, great for microservices, supports JSONB, better in Linux Docker. We use for Product Service.
**SQLite:** No server! Just a file `mydb.db`. Zero setup. Perfect for small service, mobile, dev/test. We use for Order Service to learn file vs server DB.

All 3 will run in Docker with Volumes.

### 4. Communication Flow

1. Angular -> YARP Gateway (7000) -> Product Service (5001) -> PostgreSQL
2. Angular -> YARP Gateway -> Order Service (5002) -> SQLite
3. Order Service -> Product Service (Direct HTTP via Docker Network)
4. Order Service -> RabbitMQ -> Product Service (Async - Day 26)

### 5. Production Ready Checklist (Day 28-30)
- [ ] Alpine images for small size
- [ ] Health Checks (/health endpoint)
- [ ] .dockerignore
- [ ] Environment variables not hardcoded
- [ ] README + Docs + MIT License

This architecture is intentional: Simple enough to finish in 30 days, complex enough to impress recruiter for Docker + Microservices role.
