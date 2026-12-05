# Phase 1: Docker Basics + 1 API (Day 1-5)
Day 1: What is Docker? 【entity-Zomato¦canonical_name=Zomato】 Box analogy + Install + hello-world
Day 2: Dockerfile + Dockerize Product API (.NET 10, no DB)
Day 3: SQL Server in Docker + Volumes (why data disappears)
Day 4: API talks to SQL Server + Networks (container name vs localhost)
Day 5: docker-compose - Combine API + SQL in one file

# Phase 2: 2 Microservices + PostgreSQL (Day 6-12)
Day 6: Split to 2 services - Create Order Service
Day 7: PostgreSQL in Docker - Why microservices use different DBs
Day 8: Service Discovery - How Order calls Product via http://product-service
Day 9: docker-compose v2 - 4 containers (2 APIs + 2 DBs)
Day 10: Inter-service HTTP call - Order checks Product stock
Day 11: Env Variables & Secrets in Docker
Day 12: Health Checks + Restart Policy

# Phase 3: SQLite + DB Comparison (Day 13-18)
Day 13: Add SQLite for Order Service - File vs Server DB
Day 14: SQL Server vs PostgreSQL vs SQLite - When to use what
Day 15: EF Core Migrations in Docker (auto-migrate on container start)
Day 16: Seed Data in Docker
Day 17: Refactor - Product->PostgreSQL, Order->SQLite, SQL Server as prod option
Day 18: Clean up - One docker-compose for all DBs with volumes

# Phase 4: Angular Client (Day 19-23)
Day 19: Angular + Dockerfile (Multi-stage) + Fix CORS in Docker
Day 20: Nginx for Angular - Why we need it in Docker
Day 21: Wire Angular to Product & Order APIs via Gateway
Day 22: Full stack docker-compose - Frontend + Backend
Day 23: Buffer / Bug fix day

# Phase 5: Gateway + Caching + Messaging (Day 24-27)
Day 24: YARP API Gateway - Single entry point :7000
Day 25: Redis in Docker + Cache Product Service
Day 26: RabbitMQ in Docker - Async OrderCreated event
Day 27: Logs, docker logs, health endpoints

# Phase 6: Production Ready (Day 28-30)
Day 28: Optimize images - Alpine, .dockerignore
Day 29: Final README, ARCHITECTURE.md polish
Day 30: Push to GitHub public with clean commits