# Day 3: PostgreSQL in Docker and volumes

## What I learned
- A container's filesystem is temporary; removing the container deletes its data.
- A volume is storage managed by Docker outside the container, so it survives
  `docker rm`.
- Named volumes (databases) vs bind mounts (sharing my own files) vs anonymous volumes (avoid).
- Postgres stores its data in /var/lib/postgresql/data, which is what I mounted.
- `docker volume rm` is what actually deletes the data permanently.

## What I built
- Ran postgres:17-alpine, created a products table, and tested persistence with and
  without a named volume (pgdata).

## What broke / what surprised me
- Without a volume, after recreating the container I got the error: ____
- With a volume, the data after recreating the container was: ____
- Mountpoint shown by `docker volume inspect`: ____

## Commands to remember
docker volume create / ls / inspect / rm
docker run -v pgdata:/var/lib/postgresql/data ...
docker exec -it <name> psql -U postgres -d <db>

## Interview questions I can now answer
**Why do database containers need volumes?**
Container storage is ephemeral. A volume stores data outside the container lifecycle
so removing or recreating the container does not lose it.

**Named volume vs bind mount?**
Named volumes are managed by Docker and best for persistent data like databases.
Bind mounts map a specific host path and suit development (for example, live code).

## Next
Day 4: connect the API to Postgres and learn Docker networks.