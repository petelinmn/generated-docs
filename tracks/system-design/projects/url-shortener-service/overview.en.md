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

1. О
2. д
3. и
4. н
5.  
6. э
7. к
8. з
9. е
10. м
11. п
12. л
13. я
14. р
15.  
16. с
17.  
18. х
19. р
20. а
21. н
22. и
23. л
24. и
25. щ
26. е
27. м
28.  
29. б
30. е
31. з
32.  
33. к
34. э
35. ш
36. а
37. .

## Definition of done

- К
- э
- ш
-  
- у
- м
- е
- н
- ь
- ш
- а
- е
- т
-  
- з
- а
- д
- е
- р
- ж
- к
- у
-  
- ч
- т
- е
- н
- и
- я
- ,
-  
- а
-  
- т
- а
- б
- л
- и
- ц
- а
-  
- з
- а
- м
- е
- р
- о
- в
-  
- п
- о
- к
- а
- з
- ы
- в
- а
- е
- т
-  
- н
- а
- с
- к
- о
- л
- ь
- к
- о
- .

## Hints

<details><summary>Stuck on codes</summary>

If the code is derived from a numeric counter by base62 encoding there are no collisions by construction; it is enough that the counter increments atomically in the storage ([04 · Data storage](../../modules/04-data-storage/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
