---
title: "Docker Compose: advanced"
lang: en
track: docker
kind: module
doc: advanced
slug: 06-compose
part: 1
tags: [docker,docker-compose,compose-file,services,multi-container]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Docker Compose: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The fragments below were not run as a full project; the syntax follows the Compose Specification reference.

## Variables and .env

```yaml
services:
  web:
    image: nginx:${NGINX_TAG:-1.27-alpine}
    ports:
      - "${WEB_PORT:-18082}:80"
```

Compose substitutes `${VARIABLE}` from the shell environment and the `.env` file next to `compose.yaml`; `:-value` is the default. Do not commit secrets in `.env` (the file must be in `.gitignore`).

## Service readiness: healthcheck and depends_on

```yaml
services:
  db:
    image: postgres:17-alpine
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U postgres"]
      interval: 5s
      retries: 10
  app:
    image: learn/app:1
    depends_on:
      db:
        condition: service_healthy
```

The short form `depends_on: [db]` sets only the start order. The form with `condition: service_healthy` waits until the `db` health check passes.

## Profiles and override files

- `profiles: [debug]` on a service: it starts only with `docker compose --profile debug up`.
- Compose reads `compose.override.yaml` next to `compose.yaml` automatically and merges it into the main one: handy for development settings.
- Several files: `docker compose -f compose.yaml -f compose.prod.yaml up`.

## Building an image in Compose

```yaml
services:
  app:
    build: .
```

`docker compose up --build` rebuilds the image from the Dockerfile in the current folder (see [module 03](../03-dockerfile/basics.en.md)).

## Best practices

- Set the project name explicitly (`name:`).
- Ports outward only for entry points; databases in the internal network.
- `healthcheck` + `condition: service_healthy` for databases.
- Configuration in variables, secrets outside the repository.
- Pin image versions.

## Common mistakes

- ❌ The short `depends_on` instead of waiting for readiness → ✅ `service_healthy`.
- ❌ A `.env` with secrets in the repository → ✅ `.gitignore`.
- ❌ The host port is taken → ✅ another port or the `WEB_PORT` variable.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [Interpolation — Compose file reference](https://docs.docker.com/reference/compose-file/interpolation/)
- [depends_on — Compose file reference](https://docs.docker.com/reference/compose-file/services/#depends_on)
- [Profiles — Docker Docs](https://docs.docker.com/compose/how-tos/profiles/)
- [Merge — Docker Docs](https://docs.docker.com/compose/how-tos/multiple-compose-files/merge/)
