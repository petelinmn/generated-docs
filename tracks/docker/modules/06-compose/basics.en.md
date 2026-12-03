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
updated: 2026-12-03
---

# Docker Compose: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on modules [04](../04-volumes-and-data/basics.en.md) and [05](../05-networking/basics.en.md). Version: Docker Compose 5.3. Output is from a real run; the progress lines ("Creating", "Starting") are removed, the final states are kept.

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

## Common beginner mistakes

- ❌ Using the outdated `docker-compose` command → ✅ `docker compose`.
- ❌ Expecting `depends_on` to wait for database readiness → ✅ a `healthcheck` is needed (see the advanced level).
- ❌ Forgetting `-v` and being surprised that data stayed → ✅ `down -v` removes volumes.
- ❌ Reaching between services by `localhost` → ✅ by service name.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [05 · Networking](../05-networking/basics.en.md), [04 · Volumes and data](../04-volumes-and-data/basics.en.md)

## Sources

- [Docker Compose overview — Docker Docs](https://docs.docker.com/compose/)
- [Compose file reference — Docker Docs](https://docs.docker.com/reference/compose-file/)
- [docker compose up — Docker Docs](https://docs.docker.com/reference/cli/docker/compose/up/)
