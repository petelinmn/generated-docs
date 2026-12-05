---
title: "Development with hot reload: advanced"
lang: en
track: docker
kind: recipe
doc: advanced
slug: hot-reload-dev
part: 2
tags: [docker,docker-compose,compose-watch,bind-mount,hot-reload,flask,development]
versions: "Docker 29.6 and Compose v5, python:3.12-slim, Flask 3"
status: draft
updated: 2026-12-05
---

# Development with hot reload: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic level](basics.en.md). Version: Docker 29.6, Compose v5.

## Compose Watch

Instead of mounting, Compose Watch watches files on the host and applies rules: `sync` copies a file into the container, `rebuild` rebuilds the image when dependencies change:

`compose.yaml`:

```yaml
services:
  web:
    build: .
    command: flask --app app run --host 0.0.0.0 --port 8000 --debug
    ports:
      - "18132:8000"
    develop:
      watch:
        - action: sync
          path: ./app.py
          target: /app/app.py
        - action: rebuild
          path: requirements.txt
```

The `docker compose watch` command is run in a separate terminal (in the example — in the background); the edit reaches the container and Flask reloads:

```console
$ docker compose -p learn-rhr2 up -d --build --wait 2>&1 | tail -0; true
$ for i in $(seq 1 30); do curl -sf localhost:18132/ >/dev/null && break; sleep 0.5; done; curl -s localhost:18132/
{
  "version": "v1"
}
$ (docker compose -p learn-rhr2 watch > watch.log 2>&1 &) ; sleep 6; sed -i 's/v1/v2/' app.py; sleep 6; curl -s localhost:18132/
{
  "version": "v2"
}
```

The file inside the container holds the new version:

```console
$ docker compose -p learn-rhr2 exec -T web grep version app.py
    return {"version": "v2"}
```

## A bind mount or Compose Watch

| Property | A bind mount | Compose Watch |
|---|---|---|
| How the file gets there | direct mounting | copying on an event |
| Dependencies | a manual rebuild is needed | the `rebuild` rule |
| Container files | visible to the host | copies, the host is not affected |
| Speed on Windows/macOS | may be lower | events and copying |

## Common mistakes

- **Mounting the whole directory over the image's code:** it shadows image files (`node_modules`, `.venv`).
- **No reload in the application:** the file is updated but the process uses the old code.
- **Debug mode in production:** it exposes the interpreter and error traces.
- **Forgetting `rebuild` for `requirements.txt`:** new dependencies will not be installed.
- **File permissions:** a container without access to what is mounted does not start.

> ⚠️ Check: the `restart` and `sync+restart` actions, the `ignore` field and Compose Watch behaviour on file deletion — see the Compose documentation; not run here.

## Related materials

- [Basic level](basics.en.md)
- [Expert level](expert.en.md)
- [06 · Docker Compose](../../modules/06-compose/overview.en.md)

## Sources

- [Docker Compose: Use Compose Watch](https://docs.docker.com/compose/how-tos/file-watch/)
- [Docker Compose: develop](https://docs.docker.com/reference/compose-file/develop/)
- [Docker: Bind mounts](https://docs.docker.com/engine/storage/bind-mounts/)
