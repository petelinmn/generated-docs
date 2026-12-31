---
title: "13 · Production: expert"
lang: en
track: fastapi
kind: module
doc: expert
slug: 13-production
part: 3
tags: [fastapi, uvicorn, deployment, graceful-shutdown, structured-logging, opentelemetry, health-check, docker]
versions: "FastAPI 0.170, Uvicorn 0.58; Python 3.12+; Linux"
status: draft
updated: 2026-12-31
---

# 13 · Production: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## How many processes

- Asynchronous code waits for the network without threads, so no more processes than cores are needed.
- In Kubernetes one process per pod is simpler: the platform scales, and metrics and memory are clear.
- There will be `processes × (pool_size + max_overflow)` database connections. Compare it with the server limit, see [the connection pool](../07-database/expert.en.md).
- `def` handlers use a pool of 40 threads per process.

## A Uvicorn reference

| Parameter | Default | Meaning |
|---|---|---|
| `--workers` | 1 or `$WEB_CONCURRENCY` | processes |
| `--limit-concurrency` | none | a limit on connections and tasks, then `503` |
| `--limit-max-requests` | none | finish the process after N requests |
| `--timeout-keep-alive` | 5 s | idle time of a connection |
| `--timeout-graceful-shutdown` | none | the limit of waiting at a stop |
| `--backlog` | 2048 | the kernel's queue of connections |
| `--proxy-headers` | on | read `X-Forwarded-*` |
| `--forwarded-allow-ips` | `127.0.0.1` | whom to trust |
| `--root-path` | empty | the prefix behind a proxy |

## Behind a proxy

A proxy terminates TLS, so the application sees `http` and the proxy's address. Uvicorn takes the real values from `X-Forwarded-For` and `X-Forwarded-Proto`, but only from trusted addresses. The value `*` is acceptable if nobody but the proxy can reach the application: otherwise a client forges an address.

`--timeout-keep-alive` must be longer than the idle time set in the balancer, otherwise it sends a request into an already closed connection and gets rare `502`s.

## The order of an update

1. A migration compatible with the old code.
2. New processes start, readiness becomes true.
3. Old ones leave balancing, get `SIGTERM`, finish their work.
4. Removing old columns in the next release.

## Gotchas

- A balancer does not learn about the stop at once: in Kubernetes a `preStop` pause of several seconds is added.
- Running migrations in `lifespan` with several processes runs them simultaneously.
- `BackgroundTasks` are lost when a process crashes: important things go to a queue.
- `/docs` is open to everybody in production until `docs_url=None, redoc_url=None, openapi_url=None` is set.
- `print` without `PYTHONUNBUFFERED` in a container stays in the buffer.
- Prometheus metrics with `--workers` show one random process.
- A scheduler in `lifespan` fires in every process.

## Interview questions

<details>
<summary>Why does an asynchronous server need several processes?</summary>


The event loop uses one core; processes use the rest.


</details>

<details>
<summary>How does liveness differ from readiness?</summary>


Liveness leads to a restart, readiness to removal from balancing.


</details>

<details>
<summary>What happens on `SIGTERM`?</summary>


New connections are not accepted, started ones finish, the end of `lifespan` runs.


</details>

<details>
<summary>How do you limit the time of a handler?</summary>


`asyncio.timeout` around waits and the timeouts of database and HTTP clients.


</details>

<details>
<summary>Why is a cache in a variable a mistake?</summary>


Every process has its own, the data diverges.


</details>

<details>
<summary>How do you link the logs of one request?</summary>


A number in a `ContextVar`, a response header, a field in every line.


</details>

<details>
<summary>What is a quick refusal?</summary>


A `503` response under overload instead of a growing queue.


</details>

<details>
<summary>Why does an application behind a proxy see `http`?</summary>


TLS ends at the proxy; `X-Forwarded-Proto` and trust in the address are needed.


</details>

<details>
<summary>Where do you run migrations?</summary>


In a separate step before the new version starts.


</details>

<details>
<summary>When is Gunicorn needed?</summary>


When its process management features are needed; Uvicorn can start and restart processes itself.


</details>

## Code review checklist

- External calls have timeouts, the body has a limit.
- There is no shared state in the memory of a process.
- Liveness does not go to the database.
- Secrets do not get into the log and the image.
- `CMD` is a list, the user is not root.
- The number of database connections is calculated.

## Related materials

- [Asynchrony and concurrency](../06-async-and-concurrency/overview.en.md)
- [Application structure](../10-project-structure/overview.en.md)
- [Django deployment](../../../django/modules/13-deployment/overview.en.md)
- [Multi-stage builds](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md)
- [Instrumenting applications](../../../observability/modules/09-instrumenting-applications/overview.en.md)
- [Delivering a Rust service](../../../rust-web/modules/12-delivery/overview.en.md)

## Sources

- [Uvicorn: settings](https://www.uvicorn.org/settings/)
- [FastAPI: behind a proxy](https://fastapi.tiangolo.com/advanced/behind-a-proxy/)
- [Kubernetes: pod termination](https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#pod-termination)
