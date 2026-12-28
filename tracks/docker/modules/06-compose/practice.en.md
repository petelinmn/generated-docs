---
title: "Practicum: Docker Compose"
lang: en
track: docker
kind: module
doc: practice
slug: 06-compose
part: 1
tags: [docker,docker-compose,compose-file,services,multi-container]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Practicum: Docker Compose

🌐 [Русский](practice.ru.md) · **English**

A project of several containers in one file: starting, checking, variables, service readiness and profiles. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Port 18082 must be free. The `docker compose` commands run in the folder with `compose.yaml`.

```bash
docker compose version --short
docker pull -q alpine:3.20
docker pull -q nginx:1.27-alpine
mkdir -p /tmp/docker06 && cd /tmp/docker06
```

```text
2.40.3-desktop.1
docker.io/library/alpine:3.20
docker.io/library/nginx:1.27-alpine
```

## Part 1. The first project

```bash
cat > compose.yaml <<'EOT'
name: learn-compose
services:
  web:
    image: nginx:1.27-alpine
    ports:
      - "${WEB_PORT:-18082}:80"
    volumes:
      - data:/usr/share/nginx/html
    depends_on:
      writer:
        condition: service_healthy
  writer:
    image: alpine:3.20
    command: sh -c "echo 'hello from compose' > /data/index.html && sleep 300"
    volumes:
      - data:/data
    healthcheck:
      test: ["CMD", "test", "-f", "/data/index.html"]
      interval: 1s
      retries: 10
  debug:
    image: alpine:3.20
    command: sleep 300
    profiles: [tools]
volumes:
  data:
EOT
docker compose --progress quiet up -d --quiet-pull
docker compose ps --format '{{.Service}} {{.State}} {{.Health}}'
curl -s http://localhost:18082
```

```text
web running
writer running healthy
hello from compose
```

**Check:** `writer` is `healthy`, the page answers `hello from compose`.

## Part 2. What the project consists of

```bash
docker compose config --services                                   # services without profiles
MSYS_NO_PATHCONV=1 docker compose exec -T web ls /usr/share/nginx/html
docker compose exec -T web wget -qO- http://writer 2>&1 | head -1  # the name resolves; nothing listens there
docker compose logs --no-log-prefix --tail 2 web
docker volume ls --filter label=com.docker.compose.project=learn-compose --format '{{.Name}}'
```

```text
writer
web
50x.html
index.html
wget: can't connect to remote host (172.22.0.2): Connection refused
2026/12/28 16:26:32 [notice] 1#1: start worker process 49
172.22.0.1 - - [28/Dec/2026:16:26:33 +0000] "GET / HTTP/1.1" 200 19 "-" "curl/8.14.1" "-"
learn-compose_data
```

## Part 3. Variables and .env

```bash
echo "WEB_PORT=18086" > .env
docker compose config | grep -E 'published'        # the value comes from .env
docker compose --progress quiet up -d              # recreates only what changed
sleep 1
curl -s http://localhost:18086
```

```text
        published: "18086"
hello from compose
```

## Part 4. Profiles and override files

```bash
docker compose --profile tools config --services
cat > compose.override.yaml <<'EOT'
services:
  web:
    environment:
      MODE: dev
EOT
docker compose config | grep -E 'MODE'             # the override is merged automatically
```

```text
debug
writer
web
      MODE: dev
```

## Cleaning up

```bash
docker compose --progress quiet --profile tools down -v     # containers, network and volume
docker ps -a --filter label=com.docker.compose.project=learn-compose -q | wc -l
cd ~ && rm -rf /tmp/docker06
```

```text
0
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
