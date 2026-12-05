---
title: "Упражнения: минимальный образ"
lang: ru
track: docker
kind: recipe
doc: exercises
slug: minimal-image
part: 3
tags: [docker,image-size,alpine,slim,multi-stage,scratch,static-binary]
versions: "Docker 29.6, python:3.12-slim, python:3.12-alpine, alpine:3.22, scratch"
status: draft
updated: 2026-12-05
---

# Упражнения: минимальный образ

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте. Решения проверены запуском.

## 1. 🟢 slim и alpine

**Задача:** соберите один сервис на `slim` и `alpine` и сравните размеры.

**Ожидаемый результат:** образ на alpine заметно меньше.

<details><summary>Подсказка</summary>

замените базу в `FROM`.

</details>

<details><summary>Решение</summary>

`app.py`:

```python
from flask import Flask

app = Flask(__name__)


@app.get("/")
def index():
    return {"message": "hello"}
```

`requirements.txt`:

```text
flask==3.1.*
gunicorn==23.*
```

`Dockerfile`:

```text
FROM python:3.12-slim
ENV PIP_NO_CACHE_DIR=1
WORKDIR /app
COPY requirements.txt .
RUN pip install -r requirements.txt
COPY app.py .
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
```

`Dockerfile.alpine`:

```text
FROM python:3.12-alpine
ENV PIP_NO_CACHE_DIR=1
WORKDIR /app
COPY requirements.txt .
RUN pip install -r requirements.txt
COPY app.py .
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
```

```console
$ docker build -q -t learn/min:slim . > /dev/null
$ docker build -q -f Dockerfile.alpine -t learn/min:alpine . > /dev/null
$ docker image ls --format '{{.Repository}}:{{.Tag}}  {{.Size}}' | grep -E '^learn/min:(slim|alpine) ' | sort
learn/min:alpine  97.1MB
learn/min:slim  200MB
$ docker rmi -f learn/min:slim learn/min:alpine > /dev/null; echo cleaned
cleaned
```

</details>

## 2. 🟡 Статический бинарник

**Задача:** соберите программу на C статически и запустите её из `scratch`.

**Ожидаемый результат:** программа печатает `hello from scratch`.

<details><summary>Подсказка</summary>

`gcc -static` на alpine и `COPY --from=build`.

</details>

<details><summary>Решение</summary>

`hello.c`:

```text
#include <stdio.h>

int main(void) {
  puts("hello from scratch");
  return 0;
}
```

`Dockerfile.full`:

```text
FROM alpine:3.22
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -Os -o /hello hello.c
CMD ["/hello"]
```

`Dockerfile`:

```text
FROM alpine:3.22 AS build
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -Os -o /hello hello.c

FROM scratch
COPY --from=build /hello /hello
CMD ["/hello"]
```

```console
$ docker build -q -t learn/min:c-scratch . > /dev/null
$ docker run --rm learn/min:c-scratch
hello from scratch
$ docker rmi -f learn/min:c-scratch > /dev/null; echo cleaned
cleaned
```

</details>

## 3. 🔴 Сравнить размеры

**Задача:** сравните образ с компилятором и образ на `scratch`.

**Ожидаемый результат:** разница — порядки величины.

<details><summary>Подсказка</summary>

`docker image ls`.

</details>

<details><summary>Решение</summary>

`hello.c`:

```text
#include <stdio.h>

int main(void) {
  puts("hello from scratch");
  return 0;
}
```

`Dockerfile.full`:

```text
FROM alpine:3.22
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -Os -o /hello hello.c
CMD ["/hello"]
```

`Dockerfile`:

```text
FROM alpine:3.22 AS build
RUN apk add --no-cache gcc musl-dev
COPY hello.c .
RUN gcc -static -Os -o /hello hello.c

FROM scratch
COPY --from=build /hello /hello
CMD ["/hello"]
```

```console
$ docker build -q -f Dockerfile.full -t learn/min:c-full . > /dev/null
$ docker build -q -t learn/min:c-scratch . > /dev/null
$ docker image ls --format '{{.Repository}}:{{.Tag}}  {{.Size}}' | grep -E '^learn/min:c-' | sort
learn/min:c-full  253MB
learn/min:c-scratch  112kB
$ docker rmi -f learn/min:c-full learn/min:c-scratch > /dev/null; echo cleaned
cleaned
```

</details>
