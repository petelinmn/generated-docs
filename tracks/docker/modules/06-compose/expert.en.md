---
title: "Docker Compose: expert"
lang: en
track: docker
kind: module
doc: expert
slug: 06-compose
part: 1
tags: [docker,docker-compose,compose-file,services,multi-container]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Docker Compose: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: Docker Compose 5.3, the Compose Specification.

## Reference

| Service key | Purpose |
|---|---|
| `image`, `build` | an image or a build |
| `command`, `entrypoint` | override the image `CMD`/`ENTRYPOINT` |
| `environment`, `env_file` | environment variables |
| `ports`, `expose` | publishing and documenting ports |
| `volumes` | volumes, bind mounts, tmpfs |
| `networks` | attaching to networks |
| `depends_on` | start order and conditions |
| `healthcheck` | a health check |
| `restart` | the restart policy |
| `profiles` | start groups |
| `deploy.resources` | resource limits and reservations |

| Command | Purpose |
|---|---|
| `up`, `down`, `start`, `stop`, `restart` | lifecycle |
| `build`, `pull`, `push` | images |
| `ps`, `logs`, `top`, `exec`, `run` | observation and commands |
| `config`, `ls`, `cp`, `watch` | utility |

Top-level keys: `name`, `services`, `networks`, `volumes`, `configs`, `secrets`, `include`.

## Internals

- **Compose** is a client: it reads the file, builds the project model and calls the Docker Engine API; it has no daemon of its own.
- **Labels:** containers get labels `com.docker.compose.project`, `…service` and so on; Compose finds the project's resources by them (we used this label in `docker ps --filter`).
- **Idempotence:** a repeated `up` recreates only the changed services.
- **Names:** `project-service-number` for containers, `project_network` and `project_volume` for networks and volumes.

## Gotchas

### 1. Volumes after `down`

Without `-v` volumes stay: old data may "come back" on the next `up`.

### 2. A busy port

If the host port is taken, `up` fails; use a variable for the port.

### 3. `depends_on` without a condition

A container having started does not mean the service is ready.

### 4. Editing the file and `up`

Compose recreates services with changed configuration, but does not rebuild an image without `--build`.

### 5. The project name

Without `name:` the name comes from the folder; two projects with the same folder name conflict.

## Trade-offs and alternatives

- **Compose or Kubernetes:** simplicity and one host against scaling and self-healing.
- **Compose or `docker run` scripts:** declarativeness and reproducibility against flexibility.
- **Compose in production:** possible for small systems on one host, but with no load distribution across hosts.

## Interview questions

<details><summary>1. What is a Compose project?</summary>

A set of services, a network and volumes under one name, created from a compose file; resource names get the project prefix.

→ [Basics](basics.en.md#the-project-lifecycle)

</details>

<details><summary>2. How do Compose services find each other?</summary>

Compose creates a user-defined project network where DNS by service name works.

→ [Basics](basics.en.md#the-project-lifecycle)

</details>

<details><summary>3. What does `depends_on` do in the short form?</summary>

Sets the start order but does not wait for the service to be ready.

→ [Advanced](advanced.en.md#service-readiness-healthcheck-and-depends_on)

</details>

<details><summary>4. How to wait for a database to be ready?</summary>

A `healthcheck` on the database and `depends_on` with `condition: service_healthy`.

→ [Advanced](advanced.en.md#service-readiness-healthcheck-and-depends_on)

</details>

<details><summary>5. How does `down` differ from `down -v`?</summary>

`down` removes containers and networks; `-v` also the project's volumes.

→ [Basics](basics.en.md#the-project-lifecycle)

</details>

<details><summary>6. What are profiles?</summary>

Service labels: a service with `profiles` starts only when the profile is enabled.

→ [Advanced](advanced.en.md#profiles-and-override-files)

</details>

<details><summary>7. How does `compose.override.yaml` work?</summary>

It is read automatically with `compose.yaml` and merged over the main file.

→ [Advanced](advanced.en.md#profiles-and-override-files)

</details>

<details><summary>8. Gotcha: are `docker compose` and `docker-compose` the same?</summary>

No: `docker compose` is the Compose v2+ plugin, `docker-compose` is the outdated standalone v1 program.

→ [Basics](basics.en.md#common-beginner-mistakes)

</details>

<details><summary>9. How to set a default value for a variable?</summary>

`${VAR:-value}`; variables come from the environment and `.env`.

→ [Advanced](advanced.en.md#variables-and-env)

</details>

<details><summary>10. How to check the resulting configuration?</summary>

`docker compose config`: it substitutes variables and merges files.

→ [Basics](basics.en.md#main-commands)

</details>

<details><summary>11. Can Compose be used for a cluster?</summary>

No: it works on a single host; for a cluster use Kubernetes (or Swarm).

→ [Expert](expert.en.md#trade-offs-and-alternatives)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- In Kubernetes: [Deployments](../../../kubernetes/modules/05-deployments/overview.en.md)

## Sources

- [Compose Specification](https://docs.docker.com/reference/compose-file/)
- [Docker Compose CLI reference](https://docs.docker.com/reference/cli/docker/compose/)
- [How Compose works — Docker Docs](https://docs.docker.com/compose/intro/compose-application-model/)
