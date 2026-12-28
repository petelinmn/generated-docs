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
updated: 2026-12-28
---

# Compose in practice: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [module 06](../06-compose/basics.en.md). Output is from a real run (Docker Compose 5.3).

## What this module is about

In [module 06](../06-compose/basics.en.md) Compose started the whole project but the start order was weak: `depends_on` waits only for a container to start and not for a service to be ready. A shop client that starts before the API gets an error. By the end of the module the reader can:

- set a health check (`healthcheck`) and wait for the state `healthy`;
- enable auxiliary services with profiles and substitute variables;
- understand the priority of values of `.env`, the shell environment and the file `compose.override.yaml`;
- check the resulting configuration with `docker compose config`.

## The model: a project that checks itself

A **health check (healthcheck)** is a command that Docker periodically runs inside a container: code 0 means that the service works. The state of a container goes `starting` → `healthy` (or `unhealthy`). The condition `service_healthy` in `depends_on` makes a dependent service wait exactly for `healthy`. A **profile** is a label of a service: services with a profile are not started by default. **Variables** are substituted from the shell environment, then from the file `.env` and then defaults are taken (`${GREETING:-hello}`). The **file `compose.override.yaml`** is applied on top of `compose.yaml` automatically.

An analogy: a waiter does not serve a dish until the cook says "ready": "the stove is on" (the container is running) means nothing yet.

```mermaid
flowchart TD
  U[docker compose up client] --> A[start api]
  A --> H{healthcheck passes?}
  H -->|starting| H
  H -->|healthy| C[start client]
  C --> X[client prints and exits]
  D[debug service: profile off] -.->|not started| U
```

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

## A scenario: the client waits for the API to be ready

The same project with a small addition (`start_period: 3s` — a grace period at the beginning) was checked with a script: it shows the state of `api` right after the start and after waiting, the client output and the priority of a shell variable over `.env`:

`health.sh`:

```bash
#!/usr/bin/env bash
# A client that waits for a healthy api, a profile that is off by default, and variable priority.
set -u
export MSYS_NO_PATHCONV=1
cd proj
docker compose down -v >/dev/null 2>&1
echo "services (default):      $(docker compose config --services | sort | tr '\n' ' ')"
echo "services (debug profile): $(docker compose --profile debug config --services | sort | tr '\n' ' ')"
docker compose up -d api >/dev/null 2>&1
echo "api right after up:      $(docker compose ps -a --format '{{.Service}} {{.Health}}' | head -1)"
docker compose up -d client >/dev/null 2>&1       # waits until api is healthy
echo "api after waiting:       $(docker compose ps -a --format '{{.Service}} {{.Health}}' | grep '^api')"
echo "client output:           $(docker compose logs --no-log-prefix client | tr '\n' ' ')"
GREETING=shell docker compose up -d --force-recreate client >/dev/null 2>&1
echo "client with shell var:   $(docker compose logs --no-log-prefix client | tr '\n' ' ')"
docker compose down -v >/dev/null 2>&1
```

```text
services (default):      api client 
services (debug profile): api client debug 
api right after up:      api starting
api after waiting:       api healthy
client output:           <!DOCTYPE html> GREETING=from-env-file 
client with shell var:   <!DOCTYPE html> GREETING=shell
```

### Walkthrough

- The profile `debug` is not in the list of services by default; with `--profile debug` it appears.
- Right after `up -d api` the state is `starting`: the check has not passed yet.
- `up -d client` waits for `service_healthy` so by the time the client starts `api` is already `healthy` and the client gets the page (`<!DOCTYPE html>`).
- The value `GREETING=from-env-file` is taken from `.env`; when started with `GREETING=shell` the shell variable overrides `.env`.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a service must wait for a dependency to be ready | `healthcheck` + `condition: service_healthy` | `depends_on` without a condition |
| debug and rare services | `profiles` | a separate file for every case |
| values that depend on the environment | `.env`, shell variables | writing values into `compose.yaml` |
| local edits on top of a shared file | `compose.override.yaml` | editing the shared file in the repository |
| connection retries in the application | retry logic in code | waiting for readiness alone: a service may fail later |

Comparison with analogues: in Kubernetes the same role is played by readiness and liveness probes ([Kubernetes track](../../../kubernetes/overview.en.md)); in Compose the check works only at start and in `ps` and does not restart an unhealthy container.

## Try it yourself

1. Run `API_PORT=18091 docker compose --profile debug up -d`. Which services and ports do you get?
2. Run `docker compose up -d debug` without `--profile`. Does the service with a profile start?
3. Why does `command` have `$$GREETING` and not `$GREETING`?

<details>
<summary>Answers</summary>

1. `api` with port `18091->80`, `client` (it runs and exits) and `debug` (running): checked by running.
2. Yes: if a service with a profile is named explicitly in the command Compose enables its profile (checked by running).
3. A single `$` would be substituted by Compose when parsing the file from its own environment; `$$` passes `$GREETING` to the shell of the container where the variable is set in `environment`.

</details>

## Common beginner mistakes

- ❌ `depends_on` without a condition when readiness matters → ✅ `service_healthy`.
- ❌ A single `$` in `command` → ✅ `$$` if the substitution must happen inside the container.
- ❌ Expecting `.env` to override a shell variable → ✅ the shell has priority.

## Summary

- A `healthcheck` shows that a service is ready and not merely started; the states are `starting`, `healthy`, `unhealthy`.
- `depends_on` with `service_healthy` waits for readiness and without a condition only for the start.
- Profiles keep auxiliary services off by default.
- A variable value is taken from the shell, then from `.env`, then from the default value.
- `compose.override.yaml` is applied automatically; the result is visible in `docker compose config`.

**Next:** how to limit container resources and configure restarts and logs — in [module 10](../10-runtime-configuration/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [06 · Docker Compose](../06-compose/advanced.en.md)

## Sources

- [Environment variables precedence — Docker Docs](https://docs.docker.com/compose/how-tos/environment-variables/envvars-precedence/)
- [Control startup order — Docker Docs](https://docs.docker.com/compose/how-tos/startup-order/)
- [Profiles — Docker Docs](https://docs.docker.com/compose/how-tos/profiles/)
