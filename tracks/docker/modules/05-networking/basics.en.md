---
title: "Docker networking: basics"
lang: en
track: docker
kind: module
doc: basics
slug: 05-networking
part: 1
tags: [docker,networking,bridge,dns,port-publishing,network-none]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Docker networking: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-containers-and-docker/basics.en.md#publishing-ports). Output is from real runs.

## A user-defined network and DNS by name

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
$ docker network ls --filter name=learn- --format '{{.Name}} {{.Driver}}'
learn-net bridge
```

The client reached `http://learn-w1` — the container name was resolved by Docker's built-in DNS. Port 80 is the container's own port: there is no need to publish it on the host.

## The default network without DNS

```console
$ docker run -d --name learn-w2 nginx:1.27-alpine
$ docker run --rm alpine:3.20 wget -qO- -T 3 http://learn-w2
wget: bad address 'learn-w2'
```

In the `bridge` network that Docker creates itself and uses by default, container names are not resolved. So for connected containers always create your own network.

## No network

```console
$ docker run --rm --network none alpine:3.20 ip -o addr | cut -d" " -f2,4
lo 127.0.0.1/8
lo ::1/128
```

In `none` mode only loopback exists: no internal and no external connections.

## Publishing ports

To open a container port on the host, use `-p host:container` (see [module 01](../01-containers-and-docker/basics.en.md#publishing-ports): `-p 18081:80`). Between containers in the same network publishing is not needed.

| Mode | What it gives |
|---|---|
| a user-defined bridge network | isolation + DNS by name |
| the default `bridge` | connection by IP, no DNS |
| `none` | no network |
| `host` | the container uses the host network stack (Docker Desktop specifics — see the docs) |

## Common beginner mistakes

- ❌ Reaching a container as `localhost` from another container → ✅ by the service name: `localhost` inside a container is itself.
- ❌ Publishing database ports outward without need → ✅ keep it in the internal network only.
- ❌ Relying on a container's IP → ✅ the name.
- ❌ Expecting DNS in the default network → ✅ create a network.

## Related materials

- Next: [advanced theory](advanced.en.md), [06 · Docker Compose](../06-compose/overview.en.md)
- Before: [01 · Containers and Docker](../01-containers-and-docker/basics.en.md)

## Sources

- [Networking overview — Docker Docs](https://docs.docker.com/engine/network/)
- [Bridge network driver — Docker Docs](https://docs.docker.com/engine/network/drivers/bridge/)
- [Publishing ports — Docker Docs](https://docs.docker.com/engine/network/port-publishing/)
