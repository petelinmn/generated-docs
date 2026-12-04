---
title: "Project: containerizing a multi-service application"
lang: en
track: docker
kind: project
doc: overview
slug: containerize-multi-service-app
part: 2
tags: [docker, compose, healthcheck, volumes, networking]
status: draft
updated: 2026-12-04
---

# Project: containerizing a multi-service application

🌐 [Русский](overview.ru.md) · **English**

> We package an application of three services — web, API and database — into images and run it with Compose using healthchecks, volumes and networks. It reinforces Dockerfiles, volumes, networking and Compose.

**Uses modules:** [03 · Dockerfile](../../modules/03-dockerfile/overview.en.md), [04 · Volumes and data](../../modules/04-volumes-and-data/overview.en.md), [05 · Networking](../../modules/05-networking/overview.en.md), [06 · Compose](../../modules/06-compose/overview.en.md), [09 · Compose in practice](../../modules/09-compose-in-practice/overview.en.md)  
**Time:** ~5–7 h

## Requirements

### Mandatory

- Three services: a static web server, an API (any language) and a database; images and containers use the `learn-` prefix.
- `compose.yaml`: startup order through `depends_on` with `condition: service_healthy`, healthchecks on the API and the database.
- Database data lives in a named volume; after the container is recreated the data survives.
- Networks: the database is reachable only by the API, the web is exposed; one port is published.
- Configuration through environment variables and `.env` (it is in `.gitignore`); passwords are not in an image.

### Extra

- A `compose.override.yaml` for development with source mounts.
- Running processes as non-root.
- Container resource limits.

## Architecture

```mermaid
flowchart LR
    U[Browser] -->|published port| W[web]
    W --> A[api]
    A --> D[(db)]
    D --- V[(named volume)]
```

The `backend` network holds the API and the database and `frontend` holds the web and the API, so the database is not visible to the web.

## Stages

1. A Dockerfile for the API and the web server configuration.
2. A basic `compose.yaml` of three services.
3. A healthcheck and waiting for readiness.
4. A volume for the database and a data persistence check.
5. Separate networks.
6. Environment variables and `.env`.
7. Extra: override, non-root, limits.
8. A README with start and stop commands.

## Definition of done

- `docker compose up` brings everything up with one command on a clean machine.
- After `down` and another `up` the database data is in place.
- The database is unreachable from the web container.
- There are no secrets in images; `.env` is not in the repository.

## Hints

<details><summary>Stuck on startup order</summary>

`depends_on` without a condition only waits for the container to start, not to be ready: add a healthcheck and `condition: service_healthy` ([09 · Compose in practice](../../modules/09-compose-in-practice/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
