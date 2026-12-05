---
title: "Контейнеризация Python-приложения: базовая теория"
lang: ru
track: docker
kind: recipe
doc: basics
slug: containerize-python-app
part: 2
tags: [docker,dockerfile,python,flask,gunicorn,non-root,healthcheck,layer-cache]
versions: "Docker 29.6, python:3.12-slim, Flask 3, gunicorn 23"
status: draft
updated: 2026-12-05
---

# Контейнеризация Python-приложения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Проверено на Docker 29.6, образе `python:3.12-slim`, Flask 3 и gunicorn 23. Контейнеры и образы названы с префиксом `learn`, порты — свободные.

## Исходный вариант

Приложение отдаёт JSON и страницу проверки здоровья; `uid` показывает, от кого работает процесс:

`app.py`:

```python
import os
from flask import Flask, jsonify

app = Flask(__name__)


@app.get("/")
def index():
    return jsonify(message="hello", uid=os.getuid())


@app.get("/health")
def health():
    return "ok"
```

`requirements.txt`:

```text
flask==3.1.*
gunicorn==23.*
```

`Dockerfile`:

```text
FROM python:3.12-slim
WORKDIR /app
COPY . .
RUN pip install -r requirements.txt
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
```

Сборка и запуск:

```console
$ docker build -q -t learn/rpy:1 . > /dev/null && echo built
built
```

```console
$ docker run -d --name learn-rpy -p 18101:8000 learn/rpy:1 > /dev/null
$ for i in $(seq 1 30); do curl -sf localhost:18101/health >/dev/null && break; sleep 0.5; done; curl -s localhost:18101/
{"message":"hello","uid":0}
```

## Что здесь не так

- `COPY . .` перед `pip install`: любая правка кода сбрасывает кэш слоя с зависимостями.
- Процесс работает от root (`"uid":0`).
- В образ попадает всё содержимое каталога: `.git`, `.env`, кэши.
- Нет проверки здоровья.

## Улучшенный Dockerfile

`Dockerfile`:

```text
FROM python:3.12-slim

ENV PYTHONUNBUFFERED=1 PIP_NO_CACHE_DIR=1

# A fixed non-root user: numeric ids work with Kubernetes runAsNonRoot checks
RUN useradd --uid 10001 --create-home app
WORKDIR /app

# Dependencies first: this layer is rebuilt only when requirements.txt changes
COPY requirements.txt .
RUN pip install -r requirements.txt

COPY app.py .
USER app

EXPOSE 8000
HEALTHCHECK --interval=2s --timeout=2s --start-period=3s --retries=3 \
  CMD python -c "import urllib.request,sys; sys.exit(0 if urllib.request.urlopen('http://127.0.0.1:8000/health').status == 200 else 1)"
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
```

`.dockerignore`:

```text
.git
__pycache__/
*.pyc
.venv/
.env
```

Сборка и запуск:

```console
$ docker build -q -t learn/rpy:2 . > /dev/null && echo built
built
```

```console
$ docker run -d --name learn-rpy2 -p 18102:8000 learn/rpy:2 > /dev/null
$ for i in $(seq 1 30); do curl -sf localhost:18102/health >/dev/null && break; sleep 0.5; done; curl -s localhost:18102/
{"message":"hello","uid":10001}
$ sleep 5; docker inspect --format '{{.State.Health.Status}}' learn-rpy2
healthy
```

Процесс теперь работает от пользователя `app`, а `HEALTHCHECK` перевёл контейнер в состояние `healthy`:

```console
$ docker exec learn-rpy2 id
uid=10001(app) gid=10001(app) groups=10001(app)
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутый уровень](advanced.ru.md)
- [03 · Dockerfile](../../modules/03-dockerfile/overview.ru.md)

## Источники

- [Docker: Dockerfile reference](https://docs.docker.com/reference/dockerfile/)
- [Docker: Building best practices](https://docs.docker.com/build/building/best-practices/)
- [gunicorn: Settings](https://docs.gunicorn.org/en/stable/settings.html)
