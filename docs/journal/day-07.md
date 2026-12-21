# Day 7: Order Service (SQLite + layered + repository)

## What I learned
- SQLite is a file database with no server, so it needs a volume in Docker or data is
  lost with the container.
- Order Service uses Endpoints -> Service -> Repository -> DbContext: simple layered
  architecture in one project, matched to a small service.
- Repository pattern hides data access behind an interface.
- Microservice rule: each service owns its database. Order stores ProductId as a plain
  Guid (no foreign key to Product) and keeps a snapshot of name and price.
- Non-root containers need write permission on mounted folders (chown on /data).
- SQLite has limited decimal support (stored as text); status stored as string.

## What I built
- OrderService.Api (domain, DbContext, repository, service, endpoints, validation,
  exception handler), Dockerfile with /data volume, compose entry on port 5200.

## What broke / what surprised me
- Without the volume, after down/up the order was: ____
- Without chown, the error was: ____
- The database file inside the container is at: ____

## Commands to remember
docker compose exec order-api sh
docker compose up -d --build
dotnet add package Microsoft.EntityFrameworkCore.Sqlite

## Product vs Order architecture (compare for ARCHITECTURE.md)
| | Product | Order |
|---|---|---|
| DB | PostgreSQL | SQLite |
| Structure | 4 projects, CQRS | 1 project, service + repository |
| Why | richer domain, caching | simple CRUD, fewer moving parts |

## Interview questions I can now answer
**Why different architectures in different microservices?**
Each service can pick the structure that fits its complexity. Heavy layering for a
simple CRUD service is overhead.

**Why no foreign key from OrderItem to Product?**
Each microservice owns its own database. Cross-service joins create tight coupling, so
we store a reference id and a snapshot of the data.

**Repository vs direct DbContext?**
Repository hides persistence behind an interface and centralizes queries; DbContext
direct use is simpler but couples the layer to EF Core.

## Technical debt still open
- Client sends price and name (insecure) -> Day 10 (fetch from Product Service)
- Password and secrets handling -> Day 11
- EnsureCreated instead of migrations -> Day 15
- Duplicate GlobalExceptionHandler in two services -> shared BuildingBlocks later

## Next
Day 8: Order calls Product via http://product-api (service discovery, HttpClientFactory).