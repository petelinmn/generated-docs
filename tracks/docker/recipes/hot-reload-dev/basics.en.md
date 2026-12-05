---
title: "Development with hot reload: basics"
lang: en
track: docker
kind: recipe
doc: basics
slug: hot-reload-dev
part: 2
tags: [docker,docker-compose,compose-watch,bind-mount,hot-reload,flask,development]
versions: "Docker 29.6 and Compose v5, python:3.12-slim, Flask 3"
status: draft
updated: 2026-12-05
---

# Development with hot reload: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Verified on Docker 29.6 with Compose v5, `python:3.12-slim` and Flask 3.

## A bind mount

The image is built once; `command` turns on Flask's debug mode with reload, and `compose.yaml` mounts `app.py` from the host:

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

After editing the file on the host (`sed` replaces `v1` with `v2`) the application answers with the new version without a rebuild:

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

## What matters here

- The image was not rebuilt: only the file visible in the container changed.
- The reload is done by Flask itself (debug mode watches the files).
- The `app.py` file is mounted rather than the whole directory: fewer extra events and less risk of shadowing image files.

## Related materials

- [Overview](overview.en.md)
- [Advanced level](advanced.en.md)
- [04 · Volumes and data](../../modules/04-volumes-and-data/overview.en.md)

## Sources

- [Docker: Bind mounts](https://docs.docker.com/engine/storage/bind-mounts/)
- [Flask: Debug mode](https://flask.palletsprojects.com/en/stable/debugging/)
- [Docker Compose: Use Compose Watch](https://docs.docker.com/compose/how-tos/file-watch/)
