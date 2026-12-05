---
title: "An application with a database in Compose: expert"
lang: en
track: docker
kind: recipe
doc: expert
slug: compose-app-with-db
part: 2
tags: [docker,docker-compose,postgresql,healthcheck,depends-on,volumes,flask]
versions: "Docker 29.6 and Compose v5, postgres:17-alpine, python:3.12-slim, Flask 3, psycopg 3"
status: draft
updated: 2026-12-05
---

# An application with a database in Compose: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced levels](advanced.en.md). Version: Docker 29.6, Compose v5, `postgres:17-alpine`.

## Reference

| Element | Purpose | Verified |
|---|---|---|
| the named volume `pgdata` | data survives `down` | yes |
| `healthcheck` with `pg_isready` | database readiness | yes |
| `depends_on.condition: service_healthy` | start order | yes |
| `up --wait` | waiting for `healthy` | yes |
| `down` / `down -v` | keep or remove the volume | yes |
| the project name `-p` | isolating stands | yes |
| `exec -T db psql` | a client in the container | yes |
| `docker-entrypoint-initdb.d` | initial SQL scripts | not run |
| Compose secrets (`secrets`), `POSTGRES_PASSWORD_FILE` | the password not in `environment` | not run |
| `restart` and resources | resilience | not run |

> ⚠️ Check: initialization through `/docker-entrypoint-initdb.d`, Compose secrets and `POSTGRES_PASSWORD_FILE`, `restart` policies — see the postgres image and Compose documentation; not run here.

## Internals

Compose creates a network for the project in which services are reachable by name (`db`). The volume is mounted at `/var/lib/postgresql/data`: on the first start the image initializes a cluster there, on later starts it uses the existing data (so `POSTGRES_PASSWORD` takes effect only at the first initialization). The `healthy` state is assigned by the Docker daemon from the result of the `healthcheck` command.

## Gotchas

- **Changing the password in `environment` on an existing volume has no effect:** the password is set at initialization; to change it use SQL or recreate the volume.
- **`depends_on` without `condition` does not wait for database readiness:** only for the container to start.
- **A major PostgreSQL upgrade** needs a data migration; changing the image tag is not enough.
- **One volume for two stands:** use different project names.
- **Host port 5432 is already taken:** publish on a free port or do not publish.

## Trade-offs and alternatives

- **A container database or a managed one:** a container is convenient for development; in production backups and upgrades matter.
- **Migrations or `CREATE TABLE IF NOT EXISTS`:** migrations manage the schema; the simple variant fits a demonstration.
- **Compose or Kubernetes:** Compose is simpler for one machine, Kubernetes for a cluster.

> ⚠️ Check: the comparison with managed databases and migration tools (Alembic, Flyway) — see their documentation; not run.

## Interview questions

<details><summary>1. How does the application find the database in Compose?</summary>

By the service name (`db`): Compose creates a project network with DNS names of the services.

→ [basics](basics.en.md#files)

</details>

<details><summary>2. Why a `healthcheck` on the database?</summary>

The database process starts before it accepts connections; `pg_isready` determines real readiness.

→ [basics](basics.en.md#starting)

</details>

<details><summary>3. What does `depends_on` with `condition: service_healthy` do?</summary>

It starts the application only after the database became `healthy`.

→ [basics](basics.en.md#starting)

</details>

<details><summary>4. What does `up --wait` do?</summary>

It waits until the services have started and become `healthy`.

→ [basics](basics.en.md#starting)

</details>

<details><summary>5. What is kept after `docker compose down`?</summary>

Named volumes: the database data stays.

→ [basics](basics.en.md#what-happens-to-the-data)

</details>

<details><summary>6. How do you reset the state completely?</summary>

`docker compose down -v`: it removes the volumes too.

→ [advanced level](advanced.en.md#resetting-the-state)

</details>

<details><summary>7. What happens without `condition: service_healthy`?</summary>

The application starts right after the database container starts and may fail on a refused connection.

→ [advanced level](advanced.en.md#common-mistakes)

</details>

<details><summary>8. Why does changing `POSTGRES_PASSWORD` have no effect?</summary>

The password is applied at the first cluster initialization in the volume; later the saved data is used.

→ [expert level](expert.en.md#gotchas)

</details>

<details><summary>9. What is needed when upgrading a major PostgreSQL version?</summary>

A data migration (dump and restore or `pg_upgrade`); changing the image tag is not enough.

→ [expert level](expert.en.md#gotchas)

</details>

<details><summary>10. How do you run two isolated stands?</summary>

Different project names (`-p`) and ports.

→ [expert level](expert.en.md#gotchas)

</details>


## Related materials

- [Advanced level](advanced.en.md)
- [04 · Volumes and data](../../modules/04-volumes-and-data/overview.en.md)
- [09 · Compose in practice](../../modules/09-compose-in-practice/overview.en.md)

## Sources

- [Docker Compose: Compose file reference](https://docs.docker.com/reference/compose-file/)
- [Docker Hub: postgres — environment variables](https://hub.docker.com/_/postgres)
- [Docker: Volumes](https://docs.docker.com/engine/storage/volumes/)
