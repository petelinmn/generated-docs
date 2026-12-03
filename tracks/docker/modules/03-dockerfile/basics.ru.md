---
title: "Dockerfile: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 03-dockerfile
part: 1
tags: [docker,dockerfile,build-cache,entrypoint,cmd,dockerignore,pid1]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-03
---

# Dockerfile: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 02](../02-images-and-registries/basics.ru.md). Вывод — из реальных сборок (Docker Engine 29.6, BuildKit). Рабочая папка содержит `app.py`, `requirements.txt` и `Dockerfile`; `app.py` печатает свои аргументы.

## Первая сборка

```dockerfile
FROM python:3.12-alpine
WORKDIR /app
COPY requirements.txt .
RUN echo "installing dependencies" && cat requirements.txt
COPY app.py .
ENTRYPOINT ["python", "app.py"]
CMD ["--default"]
```

| Инструкция | Что делает |
|---|---|
| `FROM` | базовый образ, с него начинается сборка |
| `WORKDIR` | рабочая папка для следующих инструкций и для контейнера |
| `COPY источник цель` | копирует файлы из контекста сборки в образ |
| `RUN` | выполняет команду во время сборки и сохраняет результат слоем |
| `ENTRYPOINT` | что запускать при старте контейнера |
| `CMD` | аргументы по умолчанию для `ENTRYPOINT` (или команда, если его нет) |

Сборка: `docker build -t learn/app:1 .` — точка означает **контекст сборки** (текущую папку).

## Кэш слоёв

```console
$ docker build -t learn/app:1 .   # first build
[3/5] COPY requirements.txt .                  rebuilt
[4/5] RUN echo "installing dependencies" && ca rebuilt
[5/5] COPY app.py .                            rebuilt
$ (edit app.py) && docker build -t learn/app:2 .
[3/5] COPY requirements.txt .                  CACHED
[4/5] RUN echo "installing dependencies" && ca CACHED
[5/5] COPY app.py .                            rebuilt
```

После правки только `app.py` шаги `COPY requirements.txt` и `RUN` взяты из кэша (`CACHED`), пересобран только `COPY app.py`. Если бы `COPY . .` стоял *до* `RUN`, любая правка кода сбрасывала бы кэш установки зависимостей. Правило: сначала копируйте файлы зависимостей и устанавливайте их, затем копируйте код.

## ENTRYPOINT и CMD

```console
$ docker run --rm learn/app:2
app started with args: ['--default']
changed
$ docker run --rm learn/app:2 --custom 42   # args replace CMD, ENTRYPOINT stays
app started with args: ['--custom', '42']
changed
$ docker run --rm --entrypoint echo learn/app:2 override   # replaces ENTRYPOINT
override
```

- Аргументы после имени образа **заменяют `CMD`**, а `ENTRYPOINT` остаётся.
- Заменить `ENTRYPOINT` можно только флагом `--entrypoint`.
- Типичная схема: `ENTRYPOINT` — программа, `CMD` — аргументы по умолчанию.

## Типичные ошибки новичков

- ❌ `COPY . .` до установки зависимостей → ✅ сначала файл зависимостей, потом код.
- ❌ Много `RUN` на каждую мелочь → ✅ объединяйте связанные команды через `&&`.
- ❌ Путать `ENTRYPOINT` и `CMD` → ✅ программа и её аргументы по умолчанию.
- ❌ Забыть точку в `docker build` → ✅ нужен контекст сборки.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [02 · Образы и реестры](../02-images-and-registries/basics.ru.md)

## Источники

- [Dockerfile reference — Docker Docs](https://docs.docker.com/reference/dockerfile/)
- [Build cache — Docker Docs](https://docs.docker.com/build/cache/)
- [Best practices for Dockerfiles — Docker Docs](https://docs.docker.com/build/building/best-practices/)
