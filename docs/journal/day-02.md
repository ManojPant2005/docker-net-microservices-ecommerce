# Day 2: Dockerfile and first containerized API

## What I learned
- A Dockerfile is a recipe: each instruction creates a cached **layer**.
- **Multi-stage build**: stage 1 uses the SDK image to build; stage 2 uses the small
  ASP.NET runtime image and copies only the published output.
- Copying the .csproj and running `dotnet restore` before copying the code means the
  restore layer is cached when only code changes.
- `.dockerignore` keeps bin/, obj/, .vs/ out of the build context.
- .NET containers listen on port 8080 by default; `-p 5050:8080` maps host:container.
- Running as a non-root user (`USER $APP_UID`) is a basic security practice.

## What I built
- HelloApi with `/`, `/whoami` and `/health`, plus a multi-stage Dockerfile.

## What broke / what surprised me
- Image size, runtime-only vs SDK-based: ____ MB vs ____ MB
- Cache experiment (code change vs csproj change): ____
- Without -p, the container was not reachable from the browser because: ____

## Commands to remember
docker build -t hello-api:1.0 .
docker run -d --name hello-api -p 5050:8080 hello-api:1.0
docker ps / docker logs / docker exec -it <name> sh / docker rm -f <name>

## Interview question I can now answer
**What is a multi-stage build and why use it?**
It uses separate stages for building and running, so the final image has only the
runtime and the published app (smaller, faster to pull, smaller attack surface)
without the SDK and source code.