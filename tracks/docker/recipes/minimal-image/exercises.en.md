---
title: "Exercises: a minimal image"
lang: en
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

# Exercises: a minimal image

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers. The solutions were run.

## 1. 🟢 slim and alpine

**Task:** build one service on `slim` and `alpine` and compare the sizes.

**Expected result:** the alpine image is noticeably smaller.

<details><summary>Hint</summary>

change the base in `FROM`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 A static binary

**Task:** build a C program statically and run it from `scratch`.

**Expected result:** the program prints `hello from scratch`.

<details><summary>Hint</summary>

`gcc -static` on alpine and `COPY --from=build`.

</details>

<details><summary>Solution</summary>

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

## 3. 🔴 Compare sizes

**Task:** compare the image with the compiler and the `scratch` image.

**Expected result:** the difference is orders of magnitude.

<details><summary>Hint</summary>

`docker image ls`.

</details>

<details><summary>Solution</summary>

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
