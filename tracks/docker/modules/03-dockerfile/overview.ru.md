---
title: "Dockerfile"
lang: ru
track: docker
kind: module
doc: overview
slug: 03-dockerfile
part: 1
levels: [1, 2, 3, 4]
tags: [docker,dockerfile,build-cache,entrypoint,cmd,dockerignore,pid1]
versions: "Docker Engine 29.6, BuildKit, Dockerfile syntax 1"
status: draft
updated: 2026-12-28
---

# Dockerfile

🌐 **Русский** · [English](overview.en.md)

> Dockerfile — текстовый рецепт сборки образа: каждая инструкция добавляет слой, а порядок инструкций определяет, насколько хорошо работает кэш.

## Коротко

**Dockerfile** описывает, как собрать образ: базовый образ (`FROM`), файлы (`COPY`), команды сборки (`RUN`) и что запускать (`ENTRYPOINT`, `CMD`). Сборка идёт командой `docker build`, каждая инструкция создаёт шаг, результат которого кэшируется. Правильный порядок инструкций и файл `.dockerignore` ускоряют сборку и уменьшают образ.

## Ключевые идеи

- **Инструкция — шаг:** `FROM`, `WORKDIR`, `COPY`, `RUN`, `ENTRYPOINT`, `CMD` и другие.
- **Кэш слоёв:** шаг пересобирается, если изменилась инструкция или файлы, которые она копирует; все шаги после него — тоже.
- **Порядок важен:** редко меняющееся (зависимости) — выше, часто меняющееся (код) — ниже.
- **`ENTRYPOINT` и `CMD`:** первый — что запускать, второй — аргументы по умолчанию, которые можно заменить.
- **Exec-форма (`["a","b"]`)** запускает процесс напрямую, **shell-форма** — через `/bin/sh -c`.
- **`.dockerignore`** исключает файлы из контекста сборки.
- **PID 1:** главный процесс контейнера получает сигналы; от формы записи зависит, дойдёт ли SIGTERM.

## Минимальный пример

```dockerfile
FROM python:3.12-alpine
WORKDIR /app
COPY requirements.txt .
RUN echo "installing dependencies" && cat requirements.txt
COPY app.py .
ENTRYPOINT ["python", "app.py"]
CMD ["--default"]
```

```console
$ docker run --rm learn/app:2
app started with args: ['--default']
changed
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Воспроизводимая сборка образа приложения | Dockerfile |
| Разовый эксперимент | `docker run` и `commit` |
| Много сервисов | Dockerfile на каждый + Compose (модуль 06) |

- ❌ Не копируйте весь проект до установки зависимостей: любой правкой кода вы сбросите кэш установки.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | инструкции, `build`, кэш, `ENTRYPOINT` и `CMD` |
| [2. Продвинутая теория](advanced.ru.md) | `.dockerignore`, формы записи, PID 1 и сигналы, `--init` |
| [3. Экспертная теория](expert.ru.md) | справочник инструкций, BuildKit, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker 03-dockerfile level 5` |
| 6. Тесты | пока не создан — `/learn docker 03-dockerfile level 6` |

## Связанные материалы

- Раньше: [02 · Образы и реестры](../02-images-and-registries/overview.ru.md)
- Контейнеры: [01 · Контейнеры и Docker](../01-containers-and-docker/overview.ru.md)
- Пример приложения на Python: [трек Python](../../../python/overview.ru.md)
- Дальше: [04 · Тома и данные](../04-volumes-and-data/overview.ru.md), [06 · Docker Compose](../06-compose/overview.ru.md)
- Продвинутая сборка: [07 · Многоэтапная сборка и BuildKit](../07-multi-stage-and-buildkit/overview.ru.md)
- Основа: [Linux: пакеты](../../../linux/modules/07-packages/overview.ru.md)
- Скрипты: [Linux: Bash-скрипты](../../../linux/modules/09-bash-scripting/overview.ru.md)
- Docker action в CI: [CI/CD · 07 Переиспользование](../../../cicd/modules/07-reusable-workflows-and-actions/overview.ru.md)
- [Контейнеризация Python-приложения](../../recipes/containerize-python-app/overview.ru.md) — рецепт: кэш слоёв, не root, healthcheck
- [Контейнеризация ASP.NET Core](../../recipes/containerize-dotnet-app/overview.ru.md)
- [hadolint](../../tools/hadolint/overview.ru.md)
