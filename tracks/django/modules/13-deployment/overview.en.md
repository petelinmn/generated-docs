---
title: "13 · Deployment"
lang: en
track: django
kind: module
doc: overview
slug: 13-deployment
part: 3
levels: [1, 2, 3, 4]
tags: [django, deployment, wsgi, asgi, static-files, docker, zero-downtime]
versions: "Django 6.1, Gunicorn 27, WhiteNoise 6.12; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 13 · Deployment

🌐 [Русский](overview.ru.md) · **English**

> In production Django works under an application server, takes settings from the environment, serves static files collected in advance, and is updated so that the old and new versions can work at the same time.

## In short

The module runs a project under Gunicorn, serves static files through WhiteNoise, checks a graceful stop and examines the SQL of migrations that do not break a working site.

## Key ideas

- `runserver` is only for development.
- Secrets come from the environment, the project does not start without them.
- Names of static files contain a hash, so they are cached forever.
- On a stop the started requests are finished.
- A migration must fit both the old and the new code.

## Minimal example

```bash
export DJANGO_SETTINGS_MODULE=config.settings DJANGO_SECRET_KEY=only-for-experiments DJANGO_ALLOWED_HOSTS=127.0.0.1
django-admin collectstatic --noinput
gunicorn config.wsgi --bind 127.0.0.1:8123 --workers 2 --log-level warning &
server=$!
until curl -sf -o /dev/null http://127.0.0.1:8123/health/; do sleep 0.2; done  # wait until it is ready
curl -s http://127.0.0.1:8123/; echo
curl -s http://127.0.0.1:8123/health/; echo
style=$(curl -s http://127.0.0.1:8123/ | grep -o '/static[^"]*')
curl -sI http://127.0.0.1:8123$style | grep -iE "^HTTP|cache-control"
curl -s -o /dev/null -w "%{http_code}\n" -H "Host: evil.example" http://127.0.0.1:8123/
kill $server
```

```text
1 static file copied to '/app/staticfiles', 1 post-processed.
<link rel="stylesheet" href="/static/shop/style.79543fb40ab5.css">
{"status": "ok"}
HTTP/1.1 200 OK
Cache-Control: max-age=315360000, public, immutable
400
```

## When to use it and when not

| Situation | Choice |
|---|---|
| an ordinary site | Gunicorn (WSGI) |
| streams of events, WebSocket | Uvicorn (ASGI) |
| one server | systemd and nginx |
| many servers, frequent releases | a Docker image and an orchestrator |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | settings from the environment, static files, Gunicorn, a health check |
| [2. Advanced](advanced.en.md) | a graceful stop, migrations without downtime, a Docker image, the order of a release |
| [3. Expert](expert.en.md) | kinds of processes, choosing their number, logs, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn django 13-deployment level 5` |
| 6. Tests | not created yet — `/learn django 13-deployment level 6` |

## Related materials

- [Security](../10-security/overview.en.md)
- [Models and migrations](../03-models-and-migrations/overview.en.md)
- [Multi-stage builds](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md)
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md)
- [13 · Production (FastAPI)](../../../fastapi/modules/13-production/overview.en.md)
