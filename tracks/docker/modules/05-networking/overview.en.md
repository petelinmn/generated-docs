---
title: "Docker networking"
lang: en
track: docker
kind: module
doc: overview
slug: 05-networking
part: 1
levels: [1, 2, 3, 4]
tags: [docker,networking,bridge,dns,port-publishing,network-none]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Docker networking

🌐 [Русский](overview.ru.md) · **English**

> Containers talk through Docker's virtual networks: in a user-defined network they find each other by name, and ports are opened to the outside explicitly.

## In short

Each container has its own network stack (the `net` namespace). Docker connects containers with virtual networks. The main type is **bridge**: in a user-defined bridge network DNS works by container names, in the default network it does not. The `-p` flag opens a port to the outside. The `--network none` mode leaves only loopback.

## Key ideas

- **A user-defined bridge network:** `docker network create` and `--network name` — containers see each other by name.
- **The default bridge network:** no DNS by name; not suitable for new projects.
- **`none`:** only `lo`, full network isolation.
- **Port publishing:** `-p host:container` opens a container port on the host.
- **Ports are not published inside a network:** containers reach each other by name and container port.
- **Aliases:** `--network-alias` gives an additional name.

## Minimal example

```console
$ docker network create learn-net
<network id>
$ docker run -d --name learn-w1 --network learn-net nginx:1.27-alpine
<container id>
$ docker run --rm --network learn-net alpine:3.20 wget -qO- http://learn-w1 | head -4   # DNS by name
<!DOCTYPE html>
<html>
<head>
<title>Welcome to nginx!</title>
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to use |
|---|---|
| Several containers of one application | a user-defined bridge network |
| Access from the host | `-p` |
| A task without a network | `--network none` |
| Containers on different hosts | overlay (Swarm) or Kubernetes |

- ❌ Do not reach containers by IP addresses: they change.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | bridge, DNS by name, `-p`, `none` |
| [2. Advanced theory](advanced.en.md) | aliases, several networks, binding a port to an interface |
| [3. Expert theory](expert.en.md) | drivers, reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker 05-networking level 5` |
| 6. Tests | not created yet — `/learn docker 05-networking level 6` |

## Related materials

- Before: [01 · Containers and Docker](../01-containers-and-docker/overview.en.md), [04 · Volumes and data](../04-volumes-and-data/overview.en.md)
- Next: [06 · Docker Compose](../06-compose/overview.en.md)
- In Kubernetes: [Services](../../../kubernetes/modules/06-services/overview.en.md)
- Foundation: [Linux: networking](../../../linux/modules/10-networking/overview.en.md)
