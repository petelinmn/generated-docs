---
title: "Project: a Node.js REST service"
lang: en
track: javascript
kind: project
doc: overview
slug: rest-service
part: 2
tags: [nodejs, rest-api, testing, docker, http]
status: draft
updated: 2026-12-04
---

# Project: a Node.js REST service

🌐 [Русский](overview.ru.md) · **English**

> We build a "bookmarks" service with a REST API on Node.js: validation, storage, tests and Docker. It reinforces promises and async/await, errors, testing and working with processes.

**Uses modules:** [12 · Promises and async/await](../../modules/12-promises-and-async-await/overview.en.md), [13 · Event loop and concurrency](../../modules/13-event-loop-and-concurrency/overview.en.md), [14 · Errors and debugging](../../modules/14-errors-and-debugging/overview.en.md), [15 · Testing](../../modules/15-testing/overview.en.md)  
**Helpful materials:** [Fastify](../../libraries/fastify/overview.en.md), [Zod](../../libraries/zod/overview.en.md), [Pino](../../libraries/pino/overview.en.md)  
**Time:** ~6–8 h

## Requirements

### Mandatory

- The resource `bookmarks`: `POST`, `GET` (a list filtered by tag), `GET /:id`, `DELETE /:id`.
- Input validation (a mandatory `url` with a correct address, length limits); errors — JSON with code 400/404.
- Storage in a file or SQLite; storage access hidden behind an interface.
- Centralized error handling and graceful shutdown on `SIGTERM`.
- Tests on `node:test` call the service over HTTP on a free port; a Dockerfile to run it.

### Extra

- Structured request logs.
- Request rate limiting.
- A `/health` endpoint.

## Architecture

```mermaid
flowchart LR
    C[Client] --> R[Router]
    R --> V[Validation]
    V --> H[Handlers]
    H --> S[(Storage interface)]
    R --> E[Error handler]
    E --> C
```

The application is created by `createApp(storage)` so a test can supply an in-memory storage.

## Stages

1. The skeleton and `/health`.
2. Storage behind an interface.
3. CRUD and validation.
4. Error handling and shutdown on a signal.
5. Tests over HTTP.
6. A Dockerfile.
7. Extra: logs, limits.

## Definition of done

- `npm test` passes without external services.
- Invalid input gives 400 with a clear body rather than a crash.
- The container stops correctly on `docker stop`.
- `node_modules/` and data files are not in the repository.

## Hints

<details><summary>Stuck on tests</summary>

Start the server on port `0`: the OS gives a free port, read it from `server.address().port` ([15 · Testing](../../modules/15-testing/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
