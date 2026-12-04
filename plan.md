# Phase 1: Docker Basics + 1 API (Day 1-5)
Day 1: What is Docker? (Zomato Box analogy) + Install Docker Desktop + Your first hello-world container
Day 2: Dockerfile explained + Dockerize your existing Product API (no DB yet)
Day 3: SQL Server in Docker + Volumes explained (Why your data disappears without volume)
Day 4: Make API talk to SQL Server container + Networks explained
Day 5: docker-compose - Combine API + SQL Server in one file


# Phase 2: 2 Microservices + PostgreSQL (Day 6-12)
Day 6: Split Monolith -> Create Order Service (Clean architecture)
Day 7: PostgreSQL in Docker - Why microservices use different DBs
Day 8: Docker Networking Deep Dive - How Product & Order talk to each other
Day 9: docker-compose v2 - 3 services (Product API, Order API, 2 DBs)
Day 10: Inter-service HTTP call: Order Service calls Product Service to check stock
Day 11: Environment Variables & Secrets in Docker
Day 12: Health Checks + Restart Policy


# Phase 3: SQLite + DB Comparison (Day 13-18)
Day 13: Add SQLite for Order Service dev mode - File vs Server DB
Day 14: SQL Server vs PostgreSQL vs SQLite - When to use what (Real example)
Day 15: Data Persistence - Volumes for all 3 DBs
Day 16: EF Core Migrations in Docker - How to auto-migrate
Day 17: Seed Data in Docker
Day 18: Refactor - Product Service -> PostgreSQL, Order Service -> SQLite (Prod: SQL Server option)


# Phase 4: Angular Client (Day 19-23)
Day 19: Create Angular Client + Dockerfile for Angular (Multi-stage build explained)
Day 20: Nginx for Angular in Docker - Why we need it
Day 21: CORS in microservices - Fix it in Docker network
Day 22: Wire up Angular -> Product + Order APIs
Day 23: docker-compose for full stack - Frontend + Backend


# Phase 5: Gateway + Caching + Messaging (Day 24-27)
Day 24: API Gateway with YARP - Single entry point
Day 25: Redis in Docker + Cache Product Service
Day 26: RabbitMQ in Docker - Async Order Created event
Day 27: Observability - Logs, docker logs and health endpoints


# Phase 6: Production Ready (Day 28-30)
Day 28: Optimize Docker images (Alpine vs SDK)
Day 29: .dockerignore, README, Architecture Diagram
Day 30: Push to GitHub with clean commits + Make it public


