---
title: "Compose in practice: expert"
lang: en
track: docker
kind: module
doc: expert
slug: 09-compose-in-practice
part: 2
tags: [docker,docker-compose,healthcheck,profiles,env-file,override]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Compose in practice: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: Docker Compose 5.3, the Compose Specification.

## Reference

| Key | Purpose |
|---|---|
| `healthcheck.test` | `["CMD", …]` or `["CMD-SHELL", "…"]` |
| `healthcheck.interval`, `timeout`, `retries`, `start_period` | check parameters |
| `depends_on.<svc>.condition` | `service_started`, `service_healthy`, `service_completed_successfully` |
| `profiles` | start groups |
| `env_file`, `environment` | container variables |
| `secrets`, `configs` | secrets and configs as files |
| `include`, `extends` | reusing files and services |
| `deploy.resources` | limits and reservations |
| `restart` | `no`, `always`, `on-failure`, `unless-stopped` |

| Variable | Purpose |
|---|---|
| `COMPOSE_PROJECT_NAME` | project name |
| `COMPOSE_FILE` | list of files |
| `COMPOSE_PROFILES` | active profiles |

## Internals

- **Substitution** of variables in `compose.yaml` is done by Compose itself before sending to the Engine; variables inside the container are a separate mechanism (`environment`).
- **Health:** Docker Engine periodically runs the command in the container; the `starting`/`healthy`/`unhealthy` status is visible in `docker ps` and used by the `service_healthy` condition.
- **File merging:** a later file overrides the keys of the earlier one; lists (such as `ports`) are combined, scalars are replaced.
- **Profiles:** services without profiles always start; with a profile — only if the profile is active.

## Gotchas

### 1. `service_healthy` without a `healthcheck`

If the dependency has no health check, the condition cannot be met: `up` fails with `dependency failed to start: container … has no healthcheck configured`.

### 2. The health check runs inside the container

The `healthcheck` command runs inside the container: the image needs the utilities (`wget`, `curl`).

### 3. `$` in values

A single `$` is treated as a Compose substitution; for a literal use `$$`.

### 4. File order

The result changes: `-f a -f b` and `-f b -f a` are not equal.

### 5. Profiles and `depends_on`

If `b` depends on a service `a` whose profile is inactive, `up` prints `service "b" depends on undefined service "a": invalid compose project` (checked in our run).

## Trade-offs and alternatives

- **Secrets in Compose or an external store:** simplicity against centralized management.
- **One compose file or several:** transparency against flexibility per environment.
- **Compose or Kubernetes:** a single host against a cluster.

## Interview questions

<details><summary>1. How to wait for a service to be ready before starting a dependent one?</summary>

A `healthcheck` on the service and `depends_on: {service: {condition: service_healthy}}` on the dependent one.

→ [Basics](basics.en.md#running-and-results)

</details>

<details><summary>2. Why `$$` in `command`?</summary>

Compose substitutes `${…}` itself; `$$` passes a single `$` to the container's shell.

→ [Basics](basics.en.md#a-project-with-a-health-check-variables-and-a-profile)

</details>

<details><summary>3. What is the precedence of shell variables and `.env`?</summary>

The shell is higher: `GREETING=shell` overrode the value from `.env`.

→ [Basics](basics.en.md#running-and-results)

</details>

<details><summary>4. How to enable a profile?</summary>

`docker compose --profile debug up` (or the `COMPOSE_PROFILES` variable).

→ [Basics](basics.en.md#running-and-results)

</details>

<details><summary>5. When is `compose.override.yaml` read?</summary>

Automatically together with `compose.yaml` when no explicit `-f` is given.

→ [Basics](basics.en.md#a-project-with-a-health-check-variables-and-a-profile)

</details>

<details><summary>6. How to check the resulting configuration?</summary>

`docker compose config`: file merging, variable substitution, profiles.

→ [Basics](basics.en.md#running-and-results)

</details>

<details><summary>7. Why are `secrets` better than `environment`?</summary>

A secret is mounted as a file in `/run/secrets` and is not visible in environment variables or `inspect`.

→ [Advanced](advanced.en.md#secrets-and-configs)

</details>

<details><summary>8. How to combine several compose files?</summary>

`-f a.yaml -f b.yaml`, `include:` or `extends:`; later ones override earlier ones.

→ [Advanced](advanced.en.md#several-files-and-include)

</details>

<details><summary>9. What does `restart: unless-stopped` do in Compose?</summary>

Restarts the container after a failure and a daemon restart, but not after a manual stop.

→ [Advanced](advanced.en.md#resources-and-restart)

</details>

<details><summary>10. Gotcha: `up -d client` finished and `client` is `exited`. Is it an error?</summary>

No: a one-shot command finished; check the exit code in `docker compose ps -a`.

→ [Basics](basics.en.md#running-and-results)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- In Kubernetes: [Probes and resources](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)

## Sources

- [Compose Specification — services](https://docs.docker.com/reference/compose-file/services/)
- [Healthcheck — Dockerfile reference](https://docs.docker.com/reference/dockerfile/#healthcheck)
- [Pre-defined environment variables — Docker Docs](https://docs.docker.com/compose/how-tos/environment-variables/envvars/)
