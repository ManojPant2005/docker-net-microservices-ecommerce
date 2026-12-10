\# Docker Compose

Compose describes your whole stack (container, networks, volumes , env vars , start order) in one docker-compose.yml. It is "infrastructure as code" for local development.



Compose automatically creates a network for the project, and every service can reach the others by service name. This is what I did by hand in my Day - 04. 



The key terms:

service: a container definition(product-api, product-db)

volumes: named storage , as on Day - 03

depends-on: start order

healthcheck: how docker decides a container is ready, not just started. 





Postgres takes a few seconds to accept connections after it starts, if the API starts first, it crashes. depends\_on with a health condition fixes that.

