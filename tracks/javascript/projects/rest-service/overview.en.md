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

1. Х
2. р
3. а
4. н
5. и
6. л
7. и
8. щ
9. е
10.  
11. з
12. а
13.  
14. и
15. н
16. т
17. е
18. р
19. ф
20. е
21. й
22. с
23. о
24. м
25. .

## Definition of done

- Н
- е
- в
- а
- л
- и
- д
- н
- ы
- й
-  
- в
- в
- о
- д
-  
- д
- а
- ё
- т
-  
- 4
- 0
- 0
-  
- с
-  
- п
- о
- н
- я
- т
- н
- ы
- м
-  
- т
- е
- л
- о
- м
- ,
-  
- а
-  
- н
- е
-  
- п
- а
- д
- е
- н
- и
- е
- .

## Hints

<details><summary>Stuck on tests</summary>

Start the server on port `0`: the OS gives a free port, read it from `server.address().port` ([15 · Testing](../../modules/15-testing/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
