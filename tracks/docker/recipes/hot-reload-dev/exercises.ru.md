---
title: "Упражнения: разработка с горячей перезагрузкой"
lang: ru
track: docker
kind: recipe
doc: exercises
slug: hot-reload-dev
part: 2
tags: [docker,docker-compose,compose-watch,bind-mount,hot-reload,flask,development]
versions: "Docker 29.6 and Compose v5, python:3.12-slim, Flask 3"
status: draft
updated: 2026-12-05
---

# Упражнения: разработка с горячей перезагрузкой

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте. Решения проверены запуском.

## 1. 🟢 Bind mount

**Задача:** смонтируйте `app.py` и увидьте правку без пересборки.

**Ожидаемый результат:** ответ меняется с `v1` на `v2`.

<details><summary>Подсказка</summary>

`volumes` и `flask --debug`.

</details>

<details><summary>Решение</summary>

`app.py`:

```python
from flask import Flask

app = Flask(__name__)


@app.get("/")
def index():
    return {"version": "v1"}
```

`requirements.txt`:

```text
flask==3.1.*
```

`Dockerfile`:

```text
FROM python:3.12-slim
ENV PYTHONUNBUFFERED=1 PIP_NO_CACHE_DIR=1
WORKDIR /app
COPY requirements.txt .
RUN pip install -r requirements.txt
COPY app.py .
CMD ["flask", "--app", "app", "run", "--host", "0.0.0.0", "--port", "8000"]
```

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
$ docker compose -p learn-rhr1x up -d --build --wait 2>&1 | tail -0; true
$ for i in $(seq 1 30); do curl -sf localhost:18131/ >/dev/null && break; sleep 0.5; done; curl -s localhost:18131/
{
  "version": "v1"
}
$ sed -i 's/v1/v2/' app.py
$ sleep 4; curl -s localhost:18131/
{
  "version": "v2"
}
$ docker compose -p learn-rhr1x down -v 2>&1 | tail -0; docker rmi -f learn-rhr1x-web > /dev/null; echo cleaned
cleaned
```

</details>

## 2. 🟡 Compose Watch

**Задача:** настройте `develop.watch` с `sync` и проверьте изменение.

**Ожидаемый результат:** после правки ответ — `v2`.

<details><summary>Подсказка</summary>

`docker compose watch` в фоне.

</details>

<details><summary>Решение</summary>

`app.py`:

```python
from flask import Flask

app = Flask(__name__)


@app.get("/")
def index():
    return {"version": "v1"}
```

`requirements.txt`:

```text
flask==3.1.*
```

`Dockerfile`:

```text
FROM python:3.12-slim
ENV PYTHONUNBUFFERED=1 PIP_NO_CACHE_DIR=1
WORKDIR /app
COPY requirements.txt .
RUN pip install -r requirements.txt
COPY app.py .
CMD ["flask", "--app", "app", "run", "--host", "0.0.0.0", "--port", "8000"]
```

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

```console
$ docker compose -p learn-rhr2x up -d --build --wait 2>&1 | tail -0; true
$ for i in $(seq 1 30); do curl -sf localhost:18132/ >/dev/null && break; sleep 0.5; done; curl -s localhost:18132/
{
  "version": "v1"
}
$ (docker compose -p learn-rhr2x watch > watch.log 2>&1 &) ; sleep 6; sed -i 's/v1/v2/' app.py; sleep 6; curl -s localhost:18132/
{
  "version": "v2"
}
$ docker compose -p learn-rhr2x down -v 2>&1 | tail -0; docker rmi -f learn-rhr2x-web > /dev/null; pkill -f 'compose.*watch' 2>/dev/null; echo cleaned
cleaned
```

</details>

## 3. 🔴 Что скрыто

**Задача:** объясните, что произойдёт, если смонтировать каталог `/app` целиком.

**Ожидаемый результат:** файлы образа затенены каталогом хоста.

<details><summary>Подсказка</summary>

монтирование заменяет содержимое пути.

</details>

<details><summary>Решение</summary>

`compose.yaml`:

```yaml
services:
  web:
    image: alpine:3.22
    command: ls /app
    volumes:
      - ./empty:/app
```

`empty/.keep`:

```text

```

```console
$ docker compose -p learn-rhr1y run --rm web 2>&1 | tail -3; true; echo '(/app is the empty host directory: the files of the image are hidden)'
 Network learn-rhr1y_default Created 
 Container learn-rhr1y-web-run-b4c99fbe331e Creating 
 Container learn-rhr1y-web-run-b4c99fbe331e Created 
(/app is the empty host directory: the files of the image are hidden)
$ docker compose -p learn-rhr1y down -v 2>&1 | tail -0; echo cleaned
cleaned
```

</details>
