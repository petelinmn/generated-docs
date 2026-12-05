---
title: "Development with hot reload: expert"
lang: en
track: docker
kind: recipe
doc: expert
slug: hot-reload-dev
part: 2
tags: [docker,docker-compose,compose-watch,bind-mount,hot-reload,flask,development]
versions: "Docker 29.6 and Compose v5, python:3.12-slim, Flask 3"
status: draft
updated: 2026-12-05
---

# Development with hot reload: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced levels](advanced.en.md). Version: Docker 29.6, Compose v5.

## Reference

| Element | Purpose | Verified |
|---|---|---|
| `volumes: ./app.py:/app/app.py` | a file bind mount | yes |
| `command` with `--debug` | Flask reload | yes |
| `develop.watch` and `docker compose watch` | watching files | yes |
| `action: sync` | copying a file | yes |
| `action: rebuild` | a rebuild when dependencies change | described; not run |
| `action: restart`, `sync+restart`, `ignore` | additional modes | not run |
| `docker compose up --watch` | starting with watching | not run |
| polling reload modes on different OSes | reliability of events | not run |

> ⚠️ Check: `rebuild`, `restart`, `sync+restart`, `ignore`, `up --watch` and the behaviour of file system events on different OSes — see the Compose documentation; only `sync` and the bind mount were run here.

## Internals

A bind mount does not copy data: the container sees the host directory through Docker's file system driver (on Windows and macOS through virtualization, hence possible slowness). Compose Watch is a Compose client process: it receives host file system events and performs an action (copying a file into the container or a rebuild). Reloading code in the running process is done by the application (in the example, Flask's reloader that watches for file changes).

## Gotchas

- **The reloader must see the changes:** with copying or mounting that gives no events (some file systems) a polling mode is needed.
- **A mount hides the image's files at the same path.**
- **`flask --debug` is not for production:** the Werkzeug debugger executes code.
- **File permissions between host and container** differ; a container with a `USER` without access cannot read what is mounted.
- **Checking the production image:** the development configuration does not prove that the image works without mounting.

## Trade-offs and alternatives

- **A bind mount or Compose Watch:** simplicity and speed against explicit rules and independence from the host.
- **Developing in a container or on the host:** a container gives an identical environment, the host less overhead.
- **Dev Containers/IDE:** they embed the editor into the container.

> ⚠️ Check: the features of Dev Containers and the comparison with Compose Watch — see the documentation; not run.

## Interview questions

<details><summary>1. How does a code edit reach a running container without a rebuild?</summary>

Through a bind mount (the host file is visible in the container) or Compose Watch (copying on an event).

→ [basics](basics.en.md#a-bind-mount)

</details>

<details><summary>2. Why must the application be able to reload?</summary>

The file is updated but the process keeps the old code in memory; in the example Flask's debug mode does the reload.

→ [basics](basics.en.md#what-matters-here)

</details>

<details><summary>3. Why mount a file rather than the whole directory?</summary>

Fewer events, and the mount does not shadow image files.

→ [basics](basics.en.md#what-matters-here)

</details>

<details><summary>4. What does the `sync` action do in Compose Watch?</summary>

It copies the changed host file into the container.

→ [advanced level](advanced.en.md#compose-watch)

</details>

<details><summary>5. Why the `rebuild` action?</summary>

Dependencies cannot be synced as a file: an image rebuild is needed.

→ [advanced level](advanced.en.md#compose-watch)

</details>

<details><summary>6. How does a bind mount differ from Compose Watch?</summary>

A mount is direct access to host files; Watch is copies on events plus action rules.

→ [advanced level](advanced.en.md#a-bind-mount-or-compose-watch)

</details>

<details><summary>7. Why must `--debug` not be enabled in production?</summary>

The Werkzeug debugger executes code and exposes tracebacks.

→ [advanced level](advanced.en.md#common-mistakes)

</details>

<details><summary>8. What does a bind mount hide?</summary>

The image's files at the same path inside the container.

→ [expert level](expert.en.md#gotchas)

</details>

<details><summary>9. What if the reloader does not see changes?</summary>

Turn on a polling mode or use Compose Watch.

→ [expert level](expert.en.md#gotchas)

</details>

<details><summary>10. Is checking the dev configuration enough?</summary>

No: the image without mounting must be checked separately.

→ [expert level](expert.en.md#gotchas)

</details>


## Related materials

- [Advanced level](advanced.en.md)
- [04 · Volumes and data](../../modules/04-volumes-and-data/overview.en.md)
- [09 · Compose in practice](../../modules/09-compose-in-practice/overview.en.md)

## Sources

- [Docker Compose: Use Compose Watch](https://docs.docker.com/compose/how-tos/file-watch/)
- [Docker: Bind mounts](https://docs.docker.com/engine/storage/bind-mounts/)
- [Flask: Debug mode](https://flask.palletsprojects.com/en/stable/debugging/)
