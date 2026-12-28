---
title: "Compose in practice"
lang: en
track: docker
kind: module
doc: overview
slug: 09-compose-in-practice
part: 2
levels: [1, 2, 3, 4]
tags: [docker,docker-compose,healthcheck,profiles,env-file,override]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Compose in practice

🌐 [Русский](overview.ru.md) · **English**

> In practice a Compose project is readiness checks, environment variables, profiles and override files, not just a list of services.

## In short

Advanced Compose usage: **`healthcheck`** and `depends_on` with the `service_healthy` condition guarantee readiness order, **variables** from `.env` and the environment configure the project, **profiles** enable optional services, and **`compose.override.yaml`** adds development settings on top of the main file.

## Key ideas

- **`healthcheck`:** a command by which Docker decides that a service is healthy.
- **`depends_on: condition: service_healthy`:** the start of the dependent service waits for health.
- **Variables:** priority — the shell is above `.env`; `${VAR:-value}` sets a default.
- **Profiles:** a service with `profiles` starts only when the profile is enabled.
- **An override file:** `compose.override.yaml` is merged with `compose.yaml` automatically.
- **`docker compose config`:** shows the result after merging and substitution.

## Minimal example

```yaml
name: learn-prac
services:
  api:
    image: nginx:1.27-alpine
    ports:
      - "${API_PORT:-18090}:80"
    healthcheck:
      test: ["CMD", "wget", "-q", "-O", "/dev/null", "http://localhost/"]
      interval: 2s
      retries: 10
  client:
    image: alpine:3.20
    command: sh -c "wget -qO- http://api | head -1; echo GREETING=$$GREETING"
    environment:
      GREETING: ${GREETING:-hello}
    depends_on:
      api:
        condition: service_healthy
  debug:
    image: alpine:3.20
    command: sleep 300
    profiles: ["debug"]
```

```console
$ docker compose up -d client   # starts api first, waits for healthy
$ docker compose logs --no-log-prefix client
<!DOCTYPE html>
GREETING=from-env-file
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to use |
|---|---|
| A database must be ready before the application | `healthcheck` + `service_healthy` |
| Debug services | profiles |
| Differences between dev and prod | override files |
| Environment-specific configuration | `.env` and variables |

- ❌ Do not keep secrets in `compose.yaml` and a committed `.env`.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | healthcheck, variables, profiles, override |
| [2. Advanced theory](advanced.en.md) | variable precedence, `include`, secrets, resources |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker 09-compose-in-practice level 5` |
| 6. Tests | not created yet — `/learn docker 09-compose-in-practice level 6` |

## Related materials

- Before: [06 · Docker Compose](../06-compose/overview.en.md), [08 · Image optimization and security](../08-image-optimization-and-security/overview.en.md)
- Next: module 10 · Runtime configuration (in the [track](../../overview.en.md) roadmap)
- Deeper: [10 · Runtime configuration](../10-runtime-configuration/overview.en.md)
- [An application with a database in Compose](../../recipes/compose-app-with-db/overview.en.md) — recipe: volume, healthcheck, start order
- [lazydocker](../../tools/lazydocker/overview.en.md)
