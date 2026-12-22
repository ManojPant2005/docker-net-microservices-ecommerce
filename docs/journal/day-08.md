# Day 8: Order Service (SQLite, layered + repository pattern)

## What I learned
- Order Service uses a simple layered structure in ONE project:
  Endpoints -> Service -> Repository -> DbContext. It is matched to a small service.
  Product Service uses 4 projects + CQRS. Different services can use different structures.
- Repository pattern: the service asks IOrderRepository for data and never touches
  EF Core directly.
- OrderItem keeps ProductId as a plain Guid (no foreign key to Product). Each service
  owns its own database, so Order stores a reference and a snapshot of name and price.
- Entities protect themselves: private setters, constructor, Cancel() rule
  (a confirmed order cannot be cancelled).
- Total is calculated from the items, so EF Core must ignore it (e.Ignore).
- Include() loads related items; AsNoTracking() is for read-only queries.
- A class named OrderService inside the namespace OrderService causes confusing
  compiler errors, so the service class is named OrderAppService.
- Namespace should match the folder (OrderService.Api.Domain for the Domain folder).

## What I built
- Domain: Order, OrderItem, OrderStatus
- Data: OrderDbContext (SQLite)
- Repositories: IOrderRepository, OrderRepository
- DTOs: requests, responses and a FluentValidation validator
- Services: IOrderService, OrderAppService (I wrote CreateAsync myself)
- Clients: IProductClient, ProductClient (HttpClientFactory, timeout, error handling)
- Exceptions: ServiceUnavailableException -> mapped to HTTP 503
- Middleware: GlobalExceptionHandler (ProblemDetails)
- Endpoints and Program.cs wiring, Swagger UI

## Mistakes I made and fixed
- Red errors in IOrderService: my folder was DTOs but the code expected Dtos, and
  OrderDtos.cs was an empty class. Fix: put the records in the file and add the right using.
- OrderItem had the wrong namespace (Data.Domain), a private public-constructor and
  public setters. Fix: namespace OrderService.Api.Domain, public constructor, private setters.
- Empty placeholder classes compile without errors, so "no build errors" did not
  mean the code was finished.

## To fill in after I run it (Step 9)
- Order created in Swagger (status code): ____
- Where the orders.db file appeared: ____
- Invalid order response (400 and errors object): ____

## Commands to remember
dotnet new webapi -n OrderService.Api --use-minimal-apis
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet build

## Interview questions I can now answer
**Why different architectures in different microservices?**
Each service can use the structure that fits its complexity. Heavy layering for a simple
CRUD service adds overhead without benefit.

**Why no foreign key from OrderItem to Product?**
Each microservice owns its database. Cross-service joins create tight coupling, so the
order stores a reference id and a snapshot of the data.

**What is the repository pattern and why use it?**
It hides data access behind an interface, so business logic does not depend on EF Core
and queries live in one place.

## Technical debt still open
- Client sends price and name (insecure) -> Day 9 (take them from Product Service)
- GlobalExceptionHandler is duplicated in two services -> shared project later
- EnsureCreated instead of migrations -> Day 15
- Secrets in config -> Day 11
- No Dockerfile or compose entry for Order yet

## Next
Run Order locally, then add Dockerfile and compose, then Day 8 testing (Order calls Product).