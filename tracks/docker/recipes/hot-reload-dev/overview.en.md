---
title: "Development with hot reload"
lang: en
track: docker
kind: recipe
doc: overview
slug: hot-reload-dev
part: 2
levels: [1, 2, 3, 4]
tags: [docker,docker-compose,compose-watch,bind-mount,hot-reload,flask,development]
versions: "Docker 29.6 and Compose v5, python:3.12-slim, Flask 3"
status: draft
updated: 2027-01-02
---

# Development with hot reload

🌐 [Русский](overview.ru.md) · **English**

> Recipe: development in a container with hot reload — an edit of a file on the host is immediately visible in the running application, without rebuilding the image. Two ways: a bind mount and Compose Watch.

## In short

Rebuilding the image after every edit takes too long. There are two ways for a code edit to reach a running container. A **bind mount** mounts a host file or directory into the container: the change is visible at once. **Compose Watch** (`develop.watch` and `docker compose watch`) watches files on the host and, by rules, syncs them into the container (`sync`), restarts it (`restart`) or rebuilds the image (`rebuild`). In both cases the application itself must be able to reload when files change (here, Flask's debug mode). The basis is Compose and volumes.

## Key ideas

- For development the start command is overridden (`command`): a debug mode with reload.
- A bind mount: `./app.py:/app/app.py` — the host file is visible in the container.
- Compose Watch: the `sync`, `rebuild` (and `restart`) rules for host paths.
- `rebuild` is needed for dependency changes: they cannot be synced as a file.
- The development and production images differ: debug mode is not enabled in production.
- On Windows and macOS a bind mount may be slower; Compose Watch syncs on events.
- File permissions: the container must be able to read what is mounted.

## Minimal example

`compose.yaml`:

```yaml
services:
  web:
    build: .
    command: flask --app app run --host 0.0.0.0 --port 8000 --debug
    volumes:
      - ./app.py:/app/app.py
    ports:
      - "18131:8000"
```

```console
$ docker compose -p learn-rhr1 up -d --build --wait 2>&1 | tail -0; true
$ for i in $(seq 1 30); do curl -sf localhost:18131/ >/dev/null && break; sleep 0.5; done; curl -s localhost:18131/
{
  "version": "v1"
}
$ sed -i 's/v1/v2/' app.py
$ sleep 4; curl -s localhost:18131/
{
  "version": "v2"
}
```

## When to use and when not

| Situation | Approach |
|---|---|
| Fast iteration over code | a bind mount or Compose Watch |
| A dependency change | `rebuild` or a rebuild of the image |
| Checking the production image | a build without mounting |
| A large number of files | Compose Watch: pick the paths |

- ❌ Do not enable debug mode (`--debug`) in production.
- ❌ Do not mount the whole project directory together with `.git` and virtual environments.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a bind mount, what matters here |
| [2. Advanced theory](advanced.en.md) | Compose Watch, comparison with a mounted directory, common mistakes |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker hot-reload-dev level 5` |
| 6. Tests | not created yet — `/learn docker hot-reload-dev level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [06 · Docker Compose](../../modules/06-compose/overview.en.md)
- [04 · Volumes and data](../../modules/04-volumes-and-data/overview.en.md)
- [Containerizing a Python application](../containerize-python-app/overview.en.md)
- [An application with a database in Compose](../compose-app-with-db/overview.en.md)
