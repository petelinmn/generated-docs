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
updated: 2026-12-28
---

# Docker networking: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [module 01](../01-containers-and-docker/basics.en.md#publishing-ports). Output is from real runs.

## What this module is about

[Module 01](../01-containers-and-docker/basics.en.md) published a container port on the host. But in a shop containers talk to each other: a client goes to the API, the API goes to the database and the database must not be visible from outside. By the end of the module the reader can:

- create a user-defined network and reach a container by name;
- explain why there are no names in the default network;
- split services into networks so that the database is unreachable for a client;
- understand what `localhost` means inside a container.

## The model: virtual networks with their own DNS

A **bridge network** is a virtual switch inside the host: containers in one network see each other and in different ones do not. In a **user-defined network** Docker runs a built-in **DNS** — a name service that turns a container name into its address. A container's IP address changes at every recreation so containers are addressed by names. A container can be attached to several networks: it serves as a bridge between them.

An analogy: a network is a room in which people know each other by name. The API stands in two rooms at once: in one clients call it, in the other it talks to the database and clients do not enter the database room.

```mermaid
flowchart LR
  CL[client] --> FN[(learn-front)]
  FN --> API[learn-api]
  API --> BN[(learn-back)]
  BN --> DB[learn-db]
  CL -. no route .-> DB
```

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

## A scenario: client, API and database in different networks

The script creates the networks `learn-front` and `learn-back`. The API (`nginx`) is attached to both and the "database" (also `nginx`, as a stand-in) only to `learn-back`. The function `probe` starts a disposable container in the given network and tries to open an address:

`net.sh`:

```bash
#!/usr/bin/env bash
# Shop network: a client sees the api; only the api sees the database.
set -u
cleanup() { docker rm -f learn-api learn-db learn-plain >/dev/null 2>&1; docker network rm learn-front learn-back >/dev/null 2>&1; }
cleanup
docker network create learn-front >/dev/null
docker network create learn-back >/dev/null
docker run -d --name learn-api --network learn-front nginx:1.27-alpine >/dev/null
docker network connect learn-back learn-api
docker run -d --name learn-db --network learn-back nginx:1.27-alpine >/dev/null   # stands in for a database
sleep 2
probe() {  # $1 network, $2 target
  if docker run --rm --network "$1" alpine:3.20 wget -q -T 3 -O /dev/null "http://$2" 2>/tmp/err.txt
  then echo "from $1 to $2: reachable"
  else echo "from $1 to $2: $(head -1 /tmp/err.txt | sed 's/^wget: //')"; fi
}
probe learn-front learn-api
probe learn-front learn-db
probe learn-back learn-db
probe learn-front localhost
docker run -d --name learn-plain nginx:1.27-alpine >/dev/null
sleep 1
probe bridge learn-plain
echo "api networks: $(docker inspect -f '{{range $k,$v := .NetworkSettings.Networks}}{{$k}} {{end}}' learn-api)"
cleanup
```

```text
from learn-front to learn-api: reachable
from learn-front to learn-db: bad address 'learn-db'
from learn-back to learn-db: reachable
from learn-front to localhost: can't connect to remote host: Connection refused
from bridge to learn-plain: bad address 'learn-plain'
api networks: learn-back learn-front
```

### Walkthrough

- `learn-front → learn-api: reachable` — the name `learn-api` is resolved by the built-in DNS of the user-defined network, no port publishing is needed.
- `learn-front → learn-db: bad address` — the database is not in the client's network and its name is unknown there: isolation works without firewall rules.
- `learn-back → learn-db: reachable` — in its own network the database is visible.
- `localhost` from a container is the container itself: nobody listens on port 80 there and `Connection refused` is received.
- In the default `bridge` network the name `learn-plain` is not resolved (`bad address`) so a network of one's own is created for connected containers.
- The line `api networks` shows that the API is attached to two networks.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| services that talk to each other | a user-defined bridge network | the default network: no DNS |
| hide the database from the outside network | a separate network without `-p` | publishing the DB port on the host |
| open a service to a user | `-p host:container` | direct access by the container's IP |
| full isolation | `--network none` | any task that needs connectivity |
| several hosts | an overlay network or Kubernetes | bridge: it acts within one host |

Comparison with analogues: in Docker Compose ([module 06](../06-compose/basics.en.md)) networks are created automatically and in Kubernetes addressing by name is given by a Service ([Kubernetes track](../../../kubernetes/overview.en.md)).

## Try it yourself

1. Attach the database to the second network with `docker network connect learn-front learn-db` and repeat the check from `learn-front`. What changes?
2. Start a client with `--network none` and reach any container by name. What happens?
3. Why is `-p` not needed in the scenario to publish the API on the host?

<details>
<summary>Answers</summary>

1. The database becomes reachable from `learn-front` by name (checked by running: `reachable`); the isolation disappears so such an attachment is made deliberately.
2. `bad address`: in the `none` network there is only loopback and no DNS.
3. The client is in the same network as the API: publishing is needed only for access from the host or from an external network.

</details>

## Common beginner mistakes

- ❌ Reaching a container as `localhost` from another container → ✅ by the service name: `localhost` inside a container is itself.
- ❌ Publishing database ports outward without need → ✅ keep it in the internal network only.
- ❌ Relying on a container's IP → ✅ the name.
- ❌ Expecting DNS in the default network → ✅ create a network.

## Summary

- In a user-defined bridge network containers find each other by name through the built-in DNS; the default network has no names.
- Containers in different networks do not see each other: isolation without firewall rules.
- One container can be attached to several networks and serve as a bridge between them.
- `localhost` inside a container is the container itself.
- Ports are published only for access from the host; between containers of one network publishing is not needed.

**Next:** several containers, networks and volumes are conveniently described by one file — in [module 06 on Compose](../06-compose/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md), [06 · Docker Compose](../06-compose/overview.en.md)
- Before: [01 · Containers and Docker](../01-containers-and-docker/basics.en.md)

## Sources

- [Networking overview — Docker Docs](https://docs.docker.com/engine/network/)
- [Bridge network driver — Docker Docs](https://docs.docker.com/engine/network/drivers/bridge/)
- [Publishing ports — Docker Docs](https://docs.docker.com/engine/network/port-publishing/)
