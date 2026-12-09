# Day 4: Product Service, PostgreSQL and Docker networks

## What I learned
- Inside a container, `localhost` means that same container, not my machine and not
  other containers.
- Containers on a user-defined network reach each other by container name (Docker DNS).
- The default bridge network has no name-based DNS, so I create my own: ecomlite-net.
- From another container, I use the container port (5432), not the published host port.
- Environment variables override appsettings: `ConnectionStrings__ProductDb` overrides
  `ConnectionStrings:ProductDb` (double underscore replaces the colon).
- Dependency direction: Api -> Infrastructure -> Domain. Domain has no dependencies.

## What I built
- ProductService solution: Domain (Product), Infrastructure (ProductDbContext, Npgsql),
  Api (temporary GET/POST /api/products), and a multi-project Dockerfile.
- Product API talking to Postgres container over ecomlite-net.

## What broke / what surprised me
- Experiment A (localhost inside container): error was ____
- Experiment B (right name, wrong network): error was ____
- Experiment C (right name + network): result ____
- When I stopped product-db, the API returned: ____
- After recreating only the API container, the data was: ____ because ____

## Commands to remember
docker network create ecomlite-net
docker run --network ecomlite-net --name product-db ...
docker network ls / inspect ecomlite-net
-e "ConnectionStrings__ProductDb=Host=product-db;..."
docker logs <name> / docker ps -a

## Interview questions I can now answer
**Why can't a container reach a database using localhost?**
Each container has its own network namespace, so localhost refers to the container
itself. Use the service/container name on a shared user-defined network.

**How do containers find each other?**
Through Docker's embedded DNS on user-defined networks, which resolves container names
to internal IP addresses.

**How do you override app configuration in Docker?**
With environment variables using double underscore for nested keys.

## Technical debt I created on purpose (to fix later)
- Password in appsettings and in docker run commands -> Day 11 (secrets/env)
- EnsureCreated instead of migrations -> Day 15
- Endpoints use DbContext directly -> Day 6 (CQRS + Application layer)
- API crashes if DB is not ready -> Day 12 (health checks, restart policy)

## Next
Day 5: docker-compose to run API + Postgres with one command.


# Day 4 lab: commands that worked
