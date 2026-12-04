---
title: "Project: a URL shortener under load"
lang: en
track: system-design
kind: project
doc: overview
slug: url-shortener-service
part: 2
tags: [url-shortener, caching, load-balancing, load-testing, rest-api]
status: draft
updated: 2026-12-04
---

# Project: a URL shortener under load

🌐 [Русский](overview.ru.md) · **English**

> We implement a URL shortener and check the design with a load test: an API, a cache, several instances behind a balancer, a load test. It reinforces scaling, caching, data storage and API design.

**Uses modules:** [02 · Scalability and load balancing](../../modules/02-scalability-and-load-balancing/overview.en.md), [03 · Caching](../../modules/03-caching/overview.en.md), [04 · Data storage](../../modules/04-data-storage/overview.en.md), [05 · API design](../../modules/05-api-design/overview.en.md)  
**Time:** ~8–12 h

## Requirements

### Mandatory

- API: `POST /links` (create a short code for a URL), `GET /{code}` (a 301/302 redirect), `GET /links/{code}/stats`.
- Code generation without collisions (a counter plus base62 encoding, or a random code with a uniqueness check).
- A read cache in front of storage; the eviction policy and entry lifetime are defined and justified.
- Two or more service instances behind a balancer (everything on loopback, free ports); shared storage.
- A load test: a 100:1 read-to-write ratio; p50/p99 and requests per second measured with and without the cache.

### Extra

- Rate limiting of link creation.
- Link expiration and cleanup of expired ones.
- Asynchronous click counting that does not slow the redirect.

## Architecture

```mermaid
flowchart LR
    C[Clients] --> LB[Load balancer]
    LB --> A1[Instance 1]
    LB --> A2[Instance 2]
    A1 --> K[(Cache)]
    A2 --> K
    K --> DB[(Storage)]
    A1 --> DB
    A2 --> DB
```

The learning measurement compares options on a single machine, so relative numbers matter rather than absolute ones.

## Stages

1. Go back to the design from the learning walkthrough and write down the load assumptions.
2. One instance with storage and no cache.
3. Code generation and collision tests.
4. A cache and measuring its effect.
5. Several instances and a balancer.
6. A load test and a table of measurements.
7. Extra: limits, lifetime, asynchronous counters.
8. Conclusions: what became the bottleneck.

## Definition of done

- Two simultaneous create requests do not get the same code.
- The cache reduces read latency and the measurement table shows by how much.
- Stopping one instance does not stop service.
- Tests are deterministic; the network is loopback only.

## Hints

<details><summary>Stuck on codes</summary>

If the code is derived from a numeric counter by base62 encoding there are no collisions by construction; it is enough that the counter increments atomically in the storage ([04 · Data storage](../../modules/04-data-storage/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
