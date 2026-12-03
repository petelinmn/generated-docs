---
title: "Конфигурация во время выполнения: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 10-runtime-configuration
part: 2
tags: [docker,env-file,healthcheck,logging,ulimit,docker-update,labels]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Конфигурация во время выполнения: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 01](../01-containers-and-docker/basics.ru.md). Вывод — из реальных запусков.

## Переменные окружения

Файл `app.env`:

```text
A=1
B=two
# comment
C=three words
```

```console
$ docker run --rm --env-file app.env -e B=override alpine:3.20 sh -c 'echo "$A|$B|$C"'
1|override|three words
$ docker run --rm -e A alpine:3.20 sh -c 'echo "A=[$A]"'   # -e NAME copies from the host shell
A=[fromhost]
```

- `--env-file` читает строки `ИМЯ=значение`; комментарии `#` пропускаются, значение до конца строки (пробелы сохраняются).
- `-e ИМЯ=значение` перекрыло значение из файла (`B=override`).
- `-e ИМЯ` без значения берёт его из окружения оболочки, где запущен `docker`.

## Проверка здоровья при запуске

```console
$ docker run -d --name learn-h --health-cmd 'test -f /ready' --health-interval 1s --health-retries 2 \
    alpine:3.20 sh -c 'sleep 3; touch /ready; sleep 300'
$ docker inspect -f '{{.State.Health.Status}}' learn-h   # after 2 s
unhealthy
$ docker inspect -f '{{.State.Health.Status}}' learn-h   # after 7 s
healthy
```

Docker выполняет команду внутри контейнера каждые `--health-interval`; после `--health-retries` неудач подряд статус `unhealthy`, при успехе — `healthy`. В нашем запуске через 2 с файла `/ready` ещё не было, проверка дважды провалилась и статус был `unhealthy`; после появления файла статус стал `healthy`. В Dockerfile то же задаёт инструкция `HEALTHCHECK` ([модуль 03](../03-dockerfile/expert.ru.md#справочник)).

## Типичные ошибки новичков

- ❌ Секреты в `ENV` образа → ✅ переменные или файлы при запуске.
- ❌ Кавычки в `--env-file` ожидая, что они уберутся → ✅ в файле значение берётся как есть, без обработки кавычек.
- ❌ Считать `unhealthy` перезапуском: Docker не перезапускает контейнер сам → ✅ реакцию задаёт оркестратор.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [09 · Compose на практике](../09-compose-in-practice/basics.ru.md)

## Источники

- [Environment variables — Docker Docs](https://docs.docker.com/reference/cli/docker/container/run/#env)
- [docker run --health-cmd — Docker Docs](https://docs.docker.com/reference/cli/docker/container/run/#health-cmd)
- [HEALTHCHECK — Dockerfile reference](https://docs.docker.com/reference/dockerfile/#healthcheck)
