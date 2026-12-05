# 🚀 Getting Started - Day 1 Setup

Welcome Manoj! This doc is locked base. Follow this once.

### Prerequisites (Install Once)

1.  **Docker Desktop** - https://www.docker.com/products/docker-desktop/
    - After install, check:
    ```bash
    docker --version
    docker compose version
    ```
2.  **.NET 10 SDK** - https://dotnet.microsoft.com/download/dotnet/10.0
    ```bash
    dotnet --version # Should show 10.x
    ```
3.  **Node.js 20+** for Angular (later)
4.  **Git + VS Code + VS Code Docker Extension**

### How to Run (After Day 5, 12, 23, 30)

**Full Stack (Final Day 30):**
```bash
git clone https://github.com/YOUR_USERNAME/docker-net-microservices-ecommerce.git
cd docker-net-microservices-ecommerce
docker-compose up --build
```
- Frontend: http://localhost:4200
- Gateway: http://localhost:7000
- Product API Swagger: http://localhost:5001/swagger
- Order API Swagger: http://localhost:5002/swagger
- RabbitMQ UI: http://localhost:15672 (guest/guest)
- Redis: localhost:6379

**Stop everything:**
```bash
docker-compose down
docker-compose down -v # Also delete volumes (DB data)
```

### Day 1 Tasks (Today) - Docker Basics

1.  **Hello World:**
    ```bash
    docker run hello-world
    docker run -d -p 8080:80 --name my-nginx nginx
    # Open localhost:8080
    docker ps
    docker logs my-nginx
    docker stop my-nginx
    docker rm my-nginx
    ```

2.  **Core Commands to Remember:**
    ```bash
    docker images - List recipes
    docker ps - List running lunchboxes
    docker ps -a - List all lunchboxes
    docker volume ls - List permanent tiffins
    docker network ls - List intercoms
    ```

### Folder Setup for Day 2 Onwards

Create this now:

```bash
mkdir src
mkdir src/ProductService
mkdir src/OrderService
mkdir src/ApiGateway
mkdir src/WebClient
mkdir docs
```

### Daily Commit Rule

We commit daily. Format:
`Day X: <what you did>`

Example:
`git commit -m "Day 2: Dockerize Product API with .NET 10 multi-stage Dockerfile"`

### Troubleshooting

- **Port already in use:** `docker ps` -> `docker stop <id>`
- **Docker Desktop not running:** Start Docker Desktop app first
- **Permission denied:** Run terminal as Admin on Windows

Next: Say "Day 2" to start Dockerfile for .NET 10 API.
