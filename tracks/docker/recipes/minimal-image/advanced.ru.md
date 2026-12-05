---
title: "Минимальный образ: продвинутая теория"
lang: ru
track: docker
kind: recipe
doc: advanced
slug: minimal-image
part: 3
tags: [docker,image-size,alpine,slim,multi-stage,scratch,static-binary]
versions: "Docker 29.6, python:3.12-slim, python:3.12-alpine, alpine:3.22, scratch"
status: draft
updated: 2026-12-05
---

# Минимальный образ: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md). Версия: Docker 29.6.

## Многоэтапная сборка для Python

Зависимости ставятся в виртуальное окружение на этапе `build`, а в итоговый образ копируется только оно:

`Dockerfile.venv`:

```text
FROM python:3.12-slim AS build
ENV PIP_NO_CACHE_DIR=1
RUN python -m venv /opt/venv
ENV PATH=/opt/venv/bin:$PATH
COPY requirements.txt .
RUN pip install -r requirements.txt

FROM python:3.12-slim
COPY --from=build /opt/venv /opt/venv
ENV PATH=/opt/venv/bin:$PATH
WORKDIR /app
COPY app.py .
CMD ["gunicorn", "-b", "0.0.0.0:8000", "app:app"]
```

Размер (строка `venv` в таблице выше) почти не отличается от обычной сборки: в итоговом образе остаётся та же база `slim`, а `pip`-кэш уже отключён. Многоэтапная сборка окупается, когда на этапе сборки нужны компилятор и заголовочные файлы (колёса компилируются), а в итоге нужен только результат.

> ⚠️ Проверить: выигрыш многоэтапной сборки для пакета с компиляцией (например, сборка C-расширения) — в этом рецепте не запускалось.

## Предельный случай: статический бинарник и scratch

Программа на C компилируется статически на этапе `build`, а в итоговый образ попадает один файл. Образ `scratch` пуст: в нём нет оболочки, библиотек и даже `ls`.

`hello.c`:

```text
#include <stdio.h>

int main(void) {
  puts("hello from scratch");
  return 0;
}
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
$ docker build -q -f Dockerfile.full -t learn/min:c-full . > /dev/null && echo full
full
$ docker build -q -t learn/min:c-scratch . > /dev/null && echo scratch
scratch
$ docker image ls --format '{{.Repository}}:{{.Tag}}  {{.Size}}' | grep -E '^learn/min:c-' | sort
learn/min:c-full  253MB
learn/min:c-scratch  112kB
$ docker run --rm learn/min:c-scratch
hello from scratch
```

Образ `scratch` занимает около 112 КБ (сам бинарник — около 82 КБ), тогда как та же программа в образе с компилятором (`c-full`) — 253 МБ: разница в три порядка.

## Что внутри

```console
$ docker run --rm learn/min:c-scratch ls / 2>&1 | head -2; true
docker: Error response from daemon: failed to create task for container: failed to create shim task: OCI runtime create failed: runc create failed: unable to start container process: error during container init: exec: "ls": executable file not found in $PATH
$ docker history --format '{{.CreatedBy}}  {{.Size}}' learn/min:c-scratch | head -3
CMD ["/hello"]  0B
COPY /hello /hello # buildkit  81.9kB
```

В образе нет `ls` (команда завершилась ошибкой запуска), и история состоит из слоя с одним файлом.

## Частые ошибки

- **Удалять файлы отдельной командой `RUN rm`:** предыдущий слой хранит их, образ не уменьшается.
- **Динамически слинкованный бинарник на `scratch`:** нет библиотек, программа не запустится.
- **`scratch` без CA-сертификатов:** HTTPS-клиент не проверит сертификаты.
- **Часовой пояс и пользователь:** в пустом образе нет `/etc/passwd`, зон времени.
- **Отладка без оболочки:** нужен отдельный образ или временный контейнер с инструментами.

## Связанные материалы

- [Базовый уровень](basics.ru.md)
- [Экспертный уровень](expert.ru.md)
- [08 · Оптимизация и безопасность образов](../../modules/08-image-optimization-and-security/overview.ru.md)

## Источники

- [Docker: Multi-stage builds](https://docs.docker.com/build/building/multi-stage/)
- [Docker: scratch](https://hub.docker.com/_/scratch)
- [Docker: Image layers](https://docs.docker.com/get-started/docker-concepts/building-images/understanding-image-layers/)
