---
title: "Docker Compose: basics"
lang: en
track: docker
kind: module
doc: basics
slug: 06-compose
part: 1
tags: [docker,docker-compose,compose-file,services,multi-container]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Docker Compose: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on modules [04](../04-volumes-and-data/basics.en.md) and [05](../05-networking/basics.en.md). Version: Docker Compose 5.3. Output is from a real run; the progress lines ("Creating", "Starting") are removed, the final states are kept.

## What this module is about

In [module 04](../04-volumes-and-data/basics.en.md) and [module 05](../05-networking/basics.en.md) volumes, networks and containers were created by separate long commands. A shop consists of several services and repeating a dozen commands at every start is inconvenient and unreliable. By the end of the module the reader can:

- describe an application of several containers with a `compose.yaml` file;
- start, view, stop and remove a whole project with one command;
- explain which networks, volumes and names Compose creates itself;
- distinguish `down` from `down -v`.

## The model: a project is a description of the desired state

**Docker Compose** reads a `compose.yaml` file listing **services** — containers with their image, ports and volumes — as well as shared **networks** and **volumes**. Everything created from one file is called a **project**; its name becomes a prefix of names. The file is declarative: it describes what must exist and `docker compose up` brings the system to that state. A shared network with DNS is created for all services of the project so services find each other by name.

An analogy: Compose is an order to set a whole table by a card: the waiter is not dictated each dish anew, they check the card, and clearing is done by it too.

```mermaid
flowchart TD
  F[compose.yaml] --> P[project learn-shop]
  P --> N[(network learn-shop_default)]
  P --> V[(volume learn-shop_pages)]
  P --> A[service api]
  P --> S[service seed]
  P --> C[service client]
  A --- N
  C --- N
  A --- V
  S --- V
```

## The compose.yaml file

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

- `name` is the project name (otherwise the folder name is used).
- `web` uses the `nginx` image, publishes port `18082` and attaches the `data` volume to the pages folder.
- `writer` writes a page into the same volume and stays alive (`sleep 300`).
- `depends_on` starts `writer` before `web`.

## The project lifecycle

```console
$ docker compose up -d
 Network learn-compose_default Created
 Volume learn-compose_data Created
 Container learn-compose-writer-1 Started
 Container learn-compose-web-1 Started
$ docker compose ps --format '{{.Service}} {{.State}}'
web running
writer running
$ curl -s http://localhost:18082
hello from compose
$ docker compose exec web ls /usr/share/nginx/html
50x.html
index.html
$ docker compose config --services
web
writer
$ docker compose down -v
 Container learn-compose-web-1 Removed
 Container learn-compose-writer-1 Removed
 Network learn-compose_default Removed
 Volume learn-compose_data Removed
$ docker ps -a --filter label=com.docker.compose.project=learn-compose -q | wc -l
0
```

- `up -d` creates the network `learn-compose_default`, the volume `learn-compose_data` and the containers `learn-compose-<service>-1`.
- The page written by `writer` is served by `web`: the volume is shared.
- `down -v` removes containers, the network and (because of `-v`) volumes. Without `-v` volumes stay.

## Main commands

| Command | What it does |
|---|---|
| `docker compose up -d` | create and start the project in the background |
| `docker compose ps` | the project's services |
| `docker compose logs [service]` | logs |
| `docker compose exec service command` | a command in a running service |
| `docker compose stop` / `start` | stop / start without removal |
| `docker compose down [-v]` | remove containers and networks (with `-v` also volumes) |
| `docker compose config` | show the resulting configuration |

## A scenario: the shop project

The service `api` is a web server serving pages from the volume `pages`; `seed` writes a catalog page into the volume once and exits; `client` is a container from which access by service name is checked. The file `compose.yaml`:

```yaml
name: learn-shop
services:
  api:
    image: nginx:1.27-alpine
    ports:
      - "18083:80"
    volumes:
      - pages:/usr/share/nginx/html
  seed:
    image: alpine:3.20
    command: ["sh", "-c", "echo 'catalog 3 items' > /pages/index.html"]
    volumes:
      - pages:/pages
  client:
    image: alpine:3.20
    command: sh -c "sleep 300"
    depends_on:
      - api
volumes:
  pages:
```

The script starts the project, checks access from the host and by name, then runs `down` and `down -v`:

`up.sh`:

```bash
#!/usr/bin/env bash
# One file, one command: the shop project with a shared volume and a client that finds the api by service name.
set -u
export MSYS_NO_PATHCONV=1
cd proj
docker compose down -v >/dev/null 2>&1
docker compose up -d --quiet-pull >/dev/null 2>&1
sleep 3
echo "services: $(docker compose config --services | sort | tr '\n' ' ')"
docker compose ps --format '{{.Service}} {{.State}}' | sort
echo "from host:   $(curl -s http://localhost:18083)"
echo "by name:     $(docker compose exec -T client wget -qO- http://api)"
echo "volume:      $(docker volume ls --filter label=com.docker.compose.project=learn-shop --format '{{.Name}}')"
docker compose down >/dev/null 2>&1
echo "after down:  containers=$(docker ps -aq --filter label=com.docker.compose.project=learn-shop | wc -l | tr -d ' ') volume=$(docker volume ls -q --filter name=learn-shop_pages)"
docker compose down -v >/dev/null 2>&1
echo "after down -v: volume=[$(docker volume ls -q --filter name=learn-shop_pages)]"
```

```text
services: api client seed 
api running
client running
from host:   catalog 3 items
by name:     catalog 3 items
volume:      learn-shop_pages
after down:  containers=0 volume=learn-shop_pages
after down -v: volume=[]
```

### Walkthrough

- `services: api client seed` — `docker compose config --services` listed the services of the file.
- `seed` is absent among the running ones: it executed its command and exited; `api` and `client` run.
- `from host: catalog 3 items` — the page written by the service `seed` is served by `api` through the shared volume and the published port 18083.
- `by name: catalog 3 items` — from `client` the address `http://api` is resolved by the service name in the project network; port publishing is not needed for this.
- After `down` there are no containers but the volume `learn-shop_pages` stayed: data is not removed without an explicit `-v`. After `down -v` the volume is gone.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a development environment of several services | Compose | a dozen `docker run` commands |
| tests with dependencies (a DB, a broker) | Compose | a shared developers' DB |
| a small server on one host | Compose | many hosts: Kubernetes ([Kubernetes track](../../../kubernetes/overview.en.md)) |
| one container | `docker run` | Compose: an extra file |

Comparison with analogues: a script of `docker run` does not track state and cannot "bring to the description"; Kubernetes solves the same task for a cluster while Compose does it for one host. Practical use (readiness checks, profiles) is in [module 09](../09-compose-in-practice/basics.en.md).

## Try it yourself

1. Start the project with `docker compose up -d --scale client=2`. Which containers appear?
2. Start the same file with `docker compose -p learn-other up -d`. How do the names change?
3. Remove the `ports` section from `api`. Does access from `client` stop working?

<details>
<summary>Answers</summary>

1. `learn-shop-client-1` and `learn-shop-client-2` (checked by running) — two instances of the service; names get numbers.
2. The project prefix changes: `learn-other-api-1`, `learn-other-client-1`; the network and volume also get the prefix `learn-other_` so two projects from one file do not conflict (except for published host ports: a second project with port 18083 does not start).
3. No: inside the project network the name and the container port (80) are enough; `ports` is needed only for access from the host.

</details>

## Common beginner mistakes

- ❌ Using the outdated `docker-compose` command → ✅ `docker compose`.
- ❌ Expecting `depends_on` to wait for database readiness → ✅ a `healthcheck` is needed (see the advanced level).
- ❌ Forgetting `-v` and being surprised that data stayed → ✅ `down -v` removes volumes.
- ❌ Reaching between services by `localhost` → ✅ by service name.

## Summary

- `compose.yaml` describes services, networks and volumes; `docker compose up -d` brings the system to the description.
- The project name becomes the prefix of container, network and volume names.
- Services of a project find each other by name in a shared network; ports are published only for access from the host.
- `down` removes containers and networks and `down -v` volumes as well.
- `depends_on` sets the start order but does not wait for a service to be ready.

**Next:** how to make images smaller and builds faster with multi-stage builds — in [module 07](../07-multi-stage-and-buildkit/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [05 · Networking](../05-networking/basics.en.md), [04 · Volumes and data](../04-volumes-and-data/basics.en.md)

## Sources

- [Docker Compose overview — Docker Docs](https://docs.docker.com/compose/)
- [Compose file reference — Docker Docs](https://docs.docker.com/reference/compose-file/)
- [docker compose up — Docker Docs](https://docs.docker.com/reference/cli/docker/compose/up/)
