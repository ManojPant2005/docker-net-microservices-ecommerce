# Day 5: Docker Compose

## What I learned

- Compose describes services, networks, volumes and env vars in one YAML file — "infrastructure as code" for local development.
- Compose automatically creates a default network for the project; services reach each other by **service name** (this is what I did by hand in Day 4).
- `${VAR}` values come from the `.env` file. `.env` is ignored by git; `.env.example` is committed.
- `depends_on` only controls **start order**. With `condition: service_healthy` plus a `healthcheck`, the API waits until Postgres is actually ready — not just started.
- Postgres takes a few seconds to accept connections after it starts. If the API starts first, it crashes. `depends_on` + health condition fixes that.
- `docker compose down` removes containers and networks but **keeps volumes**.
- `docker compose down -v` also deletes volumes (**data loss**).

## Key terms

| Term | Meaning |
|---|---|
| **service** | A container definition (`product-api`, `product-db`) |
| **volume** | Named storage, as on Day 3 |
| **depends_on** | Start order only — not readiness |
| **healthcheck** | How Docker decides a container is *ready*, not just *started* |

## What I built

- `docker-compose.yml` with:
  - `product-db` — Postgres 17 + named volume + healthcheck
  - `product-api` — built from `src/Services/Product`
- `.env` and `.env.example` for DB settings.

## What broke / what surprised me

- After `down` then `up`, my product was **still there** because **`down` removes containers and the network but keeps named volumes — the `product-pgdata` volume survived.**
- After `down -v` then `up`, my product was **gone** because **`down -v` deletes the named volume, so Postgres re-initialized from scratch on the next `up`.**
- Without `depends_on`, the API **started before Postgres was ready, failed to connect, and crashed / retried with connection errors.**
- Docker names for the network/volume created by Compose are **prefixed with the project name**: `ecomlite-microservices_default` (network) and `ecomlite-microservices_product-pgdata` (volume).
- Day 4 Experiment A error (localhost): **`localhost` inside the API container points to the API container itself, not the DB — connection refused because nothing listens on `localhost:5432` there.**
- Day 4 Experiment B error (wrong network): **the two containers were on different networks, so DNS/service-name resolution failed — `product-db` hostname was unreachable / connection timed out.**

## Commands to remember

```bash
docker compose up -d --build
docker compose ps
docker compose logs -f <service>
docker compose exec <service> <cmd>
docker compose down
docker compose down -v
docker compose config
docker compose up -d --build <service>
```

## Interview questions I can now answer

**What is Docker Compose and why use it?**
It defines a multi-container application in one file so the whole stack (services, networks, volumes, config) starts with one command and is reproducible.

**What is the difference between `depends_on` and a `healthcheck`?**
`depends_on` controls start order only. A `healthcheck` tells Docker whether the service is *ready*, and with `condition: service_healthy` the dependent service waits for it.

**Difference between `down` and `down -v`?**
`down` removes containers and networks; `down -v` also removes named volumes, so data is lost.

## Technical debt still open

- Password handling is basic (`.env`) → **Day 11**
- `EnsureCreated` instead of migrations → **Day 15**
- Endpoints use `DbContext` directly → **Day 6**
- Restart policies and deeper health checks → **Day 12**

## Next

**Day 6:** Application layer, CQRS, validation and error-handling middleware in Product Service.