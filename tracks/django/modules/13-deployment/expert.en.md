---
title: "13 · Deployment: expert"
lang: en
track: django
kind: module
doc: expert
slug: 13-deployment
part: 3
tags: [django, deployment, wsgi, asgi, static-files, docker, zero-downtime]
versions: "Django 6.1, Gunicorn 27, WhiteNoise 6.12; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 13 · Deployment: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## Kinds of workers

| Start | Simultaneous requests | When |
|---|---|---|
| `--workers N` (sync) | N | short requests behind a proxy |
| `--workers N --threads M` (gthread) | N × M | a lot of waiting for a database and a network |
| Uvicorn, `--workers N` | thousands of connections | ASGI |

Start with `2 × cores + 1` for sync and measure under load. In a container the allotted cores are counted and not the cores of the machine. Memory is multiplied by the number of processes, database connections by processes × threads.

## Gunicorn parameters

| Parameter | What for |
|---|---|
| `--timeout 30` | a sync process busy for longer is killed |
| `--graceful-timeout 30` | how long to wait for started requests |
| `--max-requests 1000`, `--max-requests-jitter 100` | a restart against memory leaks, out of step |
| `--preload` | the code is loaded before the fork: less memory, but connections must not be opened at import |
| `--forwarded-allow-ips` | which proxies to trust |

## Observation

The log is written to the standard output: the platform collects it. `LOGGING` with a JSON format gives search by fields. Sentry or its analogue collects errors. Two checks are distinguished: **liveness**, the process responds; **readiness**, the database is available. If liveness depends on the database, its failure restarts all processes at once.

## Gotchas

- `LocMemCache` is separate in every process: counters and locks diverge.
- `ALLOWED_HOSTS` rejects the platform's check by an IP: allow the name or set the `Host` header in the check.
- A 500 error with `DEBUG = False` is empty: without a log the cause is invisible.
- A long data migration in one transaction holds locks: divide it into portions in a separate command.
- `ALTER TABLE` waits for long queries, and the others line up behind it: set a `lock_timeout`.
- Rolling the code back does not roll the schema back: one more reason for compatible migrations.
- `--reload` is meant only for development.

## Interview questions

<details>
<summary>Why not `runserver`?</summary>


Not checked for security and load, reloads the code, shows errors.


</details>

<details>
<summary>Why nginx in front of Gunicorn?</summary>


HTTPS, slow clients, large files, limits. A cloud load balancer replaces it partly.


</details>

<details>
<summary>Processes or threads?</summary>


Processes use cores, threads are cheap while waiting.


</details>

<details>
<summary>Why a hash in a file name?</summary>


The file can be cached forever, a new version gets a new name.


</details>

<details>
<summary>What happens at `SIGTERM`?</summary>


Accepting stops, started requests are finished within the time limit.


</details>

<details>
<summary>How to add a required column without downtime?</summary>


`db_default`, or allow `NULL`, fill it in, then forbid.


</details>

<details>
<summary>When to run migrations?</summary>


Once, as a separate job, before starting the new code.


</details>

<details>
<summary>How does liveness differ from readiness?</summary>


The former restarts a process, the latter takes it out of balancing.


</details>

<details>
<summary>Where to keep uploaded files?</summary>


In object storage: a container's disk is temporary.


</details>

<details>
<summary>How to roll a release back?</summary>


Return the former image; the schema must then fit the old code.


</details>

## Code review checklist

- Settings are read from the environment, there are no secrets in the image.
- The migration is compatible with the previous version of the code.
- Indexes on large tables are `CONCURRENTLY`.
- There are health checks and a time limit.
- The process does not run as root.

## Related materials

- [Security](../10-security/overview.en.md)
- [Models and migrations](../03-models-and-migrations/overview.en.md)
- [Multi-stage builds](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md)
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md)

## Sources

- [Gunicorn: settings](https://docs.gunicorn.org/en/stable/settings.html)
- [Gunicorn: design](https://docs.gunicorn.org/en/stable/design.html)
