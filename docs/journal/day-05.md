\# Day 5: Docker Compose



\## What I learned

\- Compose describes services, networks, volumes and env vars in one YAML file.

\- Compose creates a default network; services reach each other by service name.

\- `${VAR}` values come from the .env file. .env is ignored by git; .env.example is committed.

\- `depends\_on` only controls start order. With `condition: service\_healthy` plus a

&#x20; healthcheck, the API waits until Postgres is actually ready.

\- `docker compose down` removes containers and network but keeps volumes.

&#x20; `docker compose down -v` also deletes volumes (data loss).



\## What I built

\- docker-compose.yml with product-db (Postgres 17 + volume + healthcheck) and

&#x20; product-api (built from src/Services/Product).

\- .env and .env.example for DB settings.



\## What broke / what surprised me

\- After `down` then `up`, my product was: \_\_\_\_ because \_\_\_\_

\- After `down -v` then `up`, my product was: \_\_\_\_ because \_\_\_\_

\- Without depends\_on, the API did: \_\_\_\_

\- Docker names for the network/volume created by Compose: \_\_\_\_

\- Day 4 Experiment A error (localhost): \_\_\_\_

\- Day 4 Experiment B error (wrong network): \_\_\_\_



\## Commands to remember

docker compose up -d --build

docker compose ps / logs -f <service> / exec <service> <cmd>

docker compose down / down -v

docker compose config

docker compose up -d --build <service>



\## Interview questions I can now answer

\*\*What is Docker Compose and why use it?\*\*

It defines a multi-container application in one file so the whole stack (services,

networks, volumes, config) starts with one command and is reproducible.



\*\*What is the difference between depends\_on and a healthcheck?\*\*

depends\_on controls start order only. A healthcheck tells Docker whether the service

is ready, and with condition service\_healthy the dependent service waits for it.



\*\*Difference between `down` and `down -v`?\*\*

down removes containers and networks; down -v also removes named volumes, so data is lost.



\## Technical debt still open

\- Password handling is basic (.env) -> Day 11

\- EnsureCreated instead of migrations -> Day 15

\- Endpoints use DbContext directly -> Day 6

\- Restart policies and deeper health checks -> Day 12



\## Next

Day 6: Application layer, CQRS, validation and error-handling middleware in Product Service.









\# Docker Compose

Compose describes your whole stack (container, networks, volumes , env vars , start order) in one docker-compose.yml. It is "infrastructure as code" for local development.



Compose automatically creates a network for the project, and every service can reach the others by service name. This is what I did by hand in my Day - 04.



The key terms:

service: a container definition(product-api, product-db)

volumes: named storage , as on Day - 03

depends-on: start order

healthcheck: how docker decides a container is ready, not just started.





Postgres takes a few seconds to accept connections after it starts, if the API starts first, it crashes. depends\_on with a health condition fixes that.

