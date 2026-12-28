---
title: "Docker Compose"
lang: en
track: docker
kind: module
doc: overview
slug: 06-compose
part: 1
levels: [1, 2, 3, 4]
tags: [docker,docker-compose,compose-file,services,multi-container]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Docker Compose

🌐 [Русский](overview.ru.md) · **English**

> Compose describes a multi-container application in one file: services, networks and volumes are brought up and removed with one command.

## In short

**Docker Compose** reads a `compose.yaml` file and creates a **project** from it: containers (services), a shared network and volumes. Instead of long `docker run` commands with a dozen flags you write a declarative description and run `docker compose up -d` and `docker compose down`.

## Key ideas

- **A service:** a description of a container (an image or a build, ports, volumes, variables, dependencies).
- **A project:** a set of services under one name; all resources get the project prefix.
- **The default network:** Compose creates a user-defined project network — services see each other by service name.
- **Top-level volumes:** declared in `volumes:` and attached to services.
- **`depends_on`:** start order; it does not check readiness by itself.
- **Commands:** `up`, `down`, `ps`, `logs`, `exec`, `config`.

## Minimal example

```yaml
name: learn-compose
services:
  web:
    image: nginx:1.27-alpine
    ports:
      - "18082:80"
    volumes:
      - data:/usr/share/nginx/html
    depends_on:
      - writer
  writer:
    image: alpine:3.20
    command: sh -c "echo 'hello from compose' > /data/index.html && sleep 300"
    volumes:
      - data:/data
volumes:
  data:
```

```console
$ docker compose up -d
$ curl -s http://localhost:18082
hello from compose
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to use |
|---|---|
| An application of several containers on one host | Compose |
| Local development with a database | Compose |
| A single container | `docker run` |
| A cluster of many nodes | Kubernetes |

- ❌ Compose is not an orchestrator replacement: it works on a single host.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | the file, `up`/`down`, the project's network and volumes |
| [2. Advanced theory](advanced.en.md) | variables, `healthcheck` and `depends_on`, profiles, override files |
| [3. Expert theory](expert.en.md) | key reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker 06-compose level 5` |
| 6. Tests | not created yet — `/learn docker 06-compose level 6` |

## Related materials

- Before: [04 · Volumes and data](../04-volumes-and-data/overview.en.md), [05 · Networking](../05-networking/overview.en.md), [03 · Dockerfile](../03-dockerfile/overview.en.md)
- Orchestration: [Kubernetes · Deployments](../../../kubernetes/modules/05-deployments/overview.en.md)
- Next: [09 · Compose in practice](../09-compose-in-practice/overview.en.md)
- [An application with a database in Compose](../../recipes/compose-app-with-db/overview.en.md) — recipe: volume, healthcheck, start order
- [Development with hot reload](../../recipes/hot-reload-dev/overview.en.md)
- [lazydocker](../../tools/lazydocker/overview.en.md)
