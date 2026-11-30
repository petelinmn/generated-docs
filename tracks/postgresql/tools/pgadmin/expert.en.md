---
title: "pgAdmin: expert"
lang: en
track: postgresql
kind: library
doc: expert
slug: pgadmin
part: 1
tags: [pgadmin,gui,administration]
versions: "pgAdmin 4 9.19, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# pgAdmin: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Reference

| Area | What there is |
|---|---|
| modes | desktop; server with pgAdmin users (the first is the administrator) |
| container | `PGADMIN_DEFAULT_EMAIL`, `PGADMIN_DEFAULT_PASSWORD` or `..._FILE`; `PGADMIN_LISTEN_PORT`; `PGADMIN_ENABLE_TLS` with `/certs/server.cert` and `server.key`; the `PGADMIN_CONFIG_*` prefix; `/pgadmin4/servers.json` |
| Query Tool | queries, plans, saving results to CSV, messages, `NOTIFY` notifications, graphs, macros |
| jobs | Backup, Restore, Import/Export |
| design | ERD Tool |

## Saved passwords

In desktop mode (since 7.2) the OS password store is used by default. Without it, and in some server authentication setups (OAuth2, Kerberos, Webserver), a master password encrypts saved passwords. Resetting the master password removes them.

## Gotchas

- pgAdmin is an application with its own users: its password is not the database role's password.
- A container without a volume loses settings when recreated.
- The Backup and Restore dialogs inherit the limits of `pg_dump` and `pg_restore`.

## Alternatives

[psql](../psql/overview.en.md) for scripts and quick diagnostics; other graphical clients by taste.

## Interview questions

**1. When is psql better than a GUI?**

<details><summary>Answer</summary>

Scripts, automation, work over SSH, reproducibility.

</details>

**2. What happens on Explain Analyze of a `DELETE`?**

<details><summary>Answer</summary>

The statement runs.

</details>

**3. What do you risk by exposing pgAdmin?**

<details><summary>Answer</summary>

It is a door to the database: password guessing and web application vulnerabilities.

</details>

## Cheat sheet

- `dpage/pgadmin4`, port 80, volume `/var/lib/pgadmin`.

## Related materials

- [Security](../../modules/13-security/overview.en.md)

## Sources

- [Master Password](https://www.pgadmin.org/docs/pgadmin4/latest/master_password.html)
- [Getting Started](https://www.pgadmin.org/docs/pgadmin4/latest/getting_started.html)
- [Container Deployment](https://www.pgadmin.org/docs/pgadmin4/latest/container_deployment.html)
