---
title: "02 · A Compose file with a database"
lang: en
track: docker
kind: code-review
doc: task
slug: 02-compose-with-database
part: 2
tags: [code-review]
versions: "Docker Engine 29, Compose 5, BuildKit"
status: draft
updated: 2026-12-16
---


# 02 · A Compose file with a database 🟡

🌐 [Русский](02-compose-with-database.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A `compose.yaml` for a team workstation: a web service and PostgreSQL. The computer is connected to a shared office network.

Requirements:

- The database password is **not stored in the repository**; without it `docker compose up` does not start.
- Image versions are pinned.
- The database data survives `docker compose down` and an image update.
- The database is not visible from the office network (only from this machine). The web service is visible: colleagues open it.
- The web starts only when the database is **ready to accept connections**, and restarts after a crash.

## Code

`compose.yaml`:

```yaml
services:
  db:
    image: postgres:latest
    environment:
      POSTGRES_PASSWORD: example123
    ports:
      - "5432:5432"
  web:
    image: learn/web:1.4
    depends_on:
      - db
    environment:
      DATABASE_URL: postgres://postgres:example123@db:5432/postgres
    ports:
      - "8080:8080"
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**6 problems:** 1 blocker, 4 important and 1 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 2 · important · the database has no volume: the data is lost**

The `postgres` image declares a `VOLUME`, so Docker creates an anonymous volume, but after `docker compose down` and a new container a new anonymous volume is created and the database looks empty (the old volume stays orphaned). A named volume is needed: `db-data:/var/lib/postgresql/data` and a top-level `volumes:` section.

**PR comment:** "Use a named volume for the data"

</details>

<details><summary>Problem 2</summary>

**Line 3 · important · the database image with the `latest` tag**

One day `docker compose pull` will bring a new major PostgreSQL version and the container will not be able to read the data directory of the old one. Pin the version (`postgres:17.12-alpine`) and move to the next major deliberately, with a dump or `pg_upgrade`.

**PR comment:** "Pin the image version"

</details>

<details><summary>Problem 3</summary>

**Lines 5 and 13 · blocker · the password is written in `compose.yaml`**

A password in the repository is visible to everyone who has read it and stays in the git history forever. The requirement: no password in the repository, and the stack does not start without it. Take the value from the environment or an `.env` file (not in git) via `${POSTGRES_PASSWORD:?message}`: the `:?` syntax stops `docker compose` with an error if the variable is empty. A password that was already committed has to be changed.

**PR comment:** "Blocker: take the password from the environment via `${VAR:?...}`"

</details>

<details><summary>Problem 4</summary>

**Line 7 · important · the database port is published on all interfaces**

`"5432:5432"` without an address listens on `0.0.0.0`: the database is open to the whole office network, and Docker bypasses the `ufw`/host firewall rules while doing so. The requirement is this machine only, hence `"127.0.0.1:5432:5432"`; if the web service is the only client, the port need not be published at all: containers see each other by service name.

**PR comment:** "Bind the port to `127.0.0.1`"

</details>

<details><summary>Problem 5</summary>

**Line 8 · minor · no restart policy**

Without `restart` a crashed container stays stopped, and after a reboot of the machine the stack does not come up. Long-running services get `restart: unless-stopped`.

**PR comment:** "Add `restart: unless-stopped`"

</details>

<details><summary>Problem 6</summary>

**Line 11 · important · `depends_on` waits for the container to start, not for the database to be ready**

The short form of `depends_on` means `service_started`: the web starts as soon as the database process is running, while it is still initializing the directory and rejects connections. It needs a `healthcheck` on the database (`pg_isready`) and `condition: service_healthy`.

**PR comment:** "Add a `healthcheck` and `service_healthy`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 15.** The web service port without an address is exactly what is needed: by the requirement colleagues from the network open it. The "port on all interfaces" remark applies to the database only.

</details>

<details><summary>Comments that do not count</summary>

The `.env` file with the password must go into `.gitignore`, with an `.env.example` kept in the repository.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/compose-with-database/compose.yaml](code/fixed/compose-with-database/compose.yaml), [code/tests/compose-with-database.bats](code/tests/compose-with-database.bats).

```bash
cd tracks/docker/code-review/code
bats tests/compose-with-database.bats
```

</details>

<details><summary>Related materials</summary>

- [Docker Compose](../modules/06-compose/overview.en.md)
- [Compose in practice](../modules/09-compose-in-practice/overview.en.md)
- [Volumes and data](../modules/04-volumes-and-data/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Compose: interpolation](https://docs.docker.com/reference/compose-file/interpolation/)
- [Compose: depends_on](https://docs.docker.com/reference/compose-file/services/#depends_on)
- [Docker: published ports and firewall](https://docs.docker.com/engine/network/packet-filtering-firewalls/)
- [Compose: volumes](https://docs.docker.com/reference/compose-file/volumes/)

</details>
