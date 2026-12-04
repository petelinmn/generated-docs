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

1. Б
2. а
3. з
4. о
5. в
6. ы
7. й
8.  
9. `
10. c
11. o
12. m
13. p
14. o
15. s
16. e
17. .
18. y
19. a
20. m
21. l
22. `
23.  
24. и
25. з
26.  
27. т
28. р
29. ё
30. х
31.  
32. с
33. е
34. р
35. в
36. и
37. с
38. о
39. в
40. .

## Definition of done

- П
- о
- с
- л
- е
-  
- `
- d
- o
- w
- n
- `
-  
- и
-  
- п
- о
- в
- т
- о
- р
- н
- о
- г
- о
-  
- `
- u
- p
- `
-  
- д
- а
- н
- н
- ы
- е
-  
- б
- а
- з
- ы
-  
- н
- а
-  
- м
- е
- с
- т
- е
- .

## Hints

<details><summary>Stuck on startup order</summary>

`depends_on` without a condition only waits for the container to start, not to be ready: add a healthcheck and `condition: service_healthy` ([09 · Compose in practice](../../modules/09-compose-in-practice/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
