---
title: "Compose in practice: basics"
lang: en
track: docker
kind: module
doc: basics
slug: 09-compose-in-practice
part: 2
tags: [docker,docker-compose,healthcheck,profiles,env-file,override]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Compose in practice: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 06](../06-compose/basics.en.md). Output is from a real run (Docker Compose 5.3).

## A project with a health check, variables and a profile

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

- `api` is nginx with a health check: `wget` to `localhost` every 2 s, up to 10 tries.
- `client` waits until `api` is healthy, then prints the first line of the response and the value of `GREETING`. `$$` is escaping: Compose does not substitute the variable but passes `$GREETING` to the container's shell.
- `debug` belongs to the `debug` profile and does not start by default.

Next to it lie two files:

```text
# .env
GREETING=from-env-file
```

```yaml
# compose.override.yaml
services:
  api:
    environment:
      MODE: dev
```

## Running and results

```console
$ docker compose config --services   # debug profile is off
api
client
$ docker compose --profile debug config --services
api
client
debug
$ docker compose up -d client   # starts api first, waits for healthy
$ docker compose ps -a --format '{{.Service}} {{.State}} {{.Health}}'
api running healthy
client exited
$ docker compose logs --no-log-prefix client
<!DOCTYPE html>
GREETING=from-env-file
$ docker compose config | grep -A1 environment   # .env and override merged
    environment:
      MODE: dev
    healthcheck:
--
    environment:
      GREETING: from-env-file
    image: alpine:3.20
$ GREETING=shell docker compose up -d --force-recreate client; logs
GREETING=shell
```

- The `debug` profile is off: `config --services` does not show `debug`; with `--profile debug` it appears.
- `up -d client` first started `api`, waited for the `healthy` status, then ran `client`; it exited (`exited`) — it is a one-shot command.
- The value of `GREETING` came from `.env`; `compose.override.yaml` added `MODE: dev` to `api` (visible in `config`).
- A shell environment variable (`GREETING=shell`) overrode `.env`.

## Common beginner mistakes

- ❌ `depends_on` without a condition when readiness matters → ✅ `service_healthy`.
- ❌ A single `$` in `command` → ✅ `$$` if the substitution must happen inside the container.
- ❌ Expecting `.env` to override a shell variable → ✅ the shell has priority.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [06 · Docker Compose](../06-compose/advanced.en.md)

## Sources

- [Environment variables precedence — Docker Docs](https://docs.docker.com/compose/how-tos/environment-variables/envvars-precedence/)
- [Control startup order — Docker Docs](https://docs.docker.com/compose/how-tos/startup-order/)
- [Profiles — Docker Docs](https://docs.docker.com/compose/how-tos/profiles/)
