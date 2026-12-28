---
title: "Docker Compose: продвинутый уровень"
lang: ru
track: docker
kind: module
doc: advanced
slug: 06-compose
part: 1
tags: [docker,docker-compose,compose-file,services,multi-container]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Docker Compose: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Фрагменты ниже не запускались как полноценный проект; синтаксис — по справочнику Compose Specification.

## Переменные и .env

```yaml
services:
  web:
    image: nginx:${NGINX_TAG:-1.27-alpine}
    ports:
      - "${WEB_PORT:-18082}:80"
```

Compose подставляет `${ПЕРЕМЕННАЯ}` из окружения оболочки и файла `.env` рядом с `compose.yaml`; `:-значение` — значение по умолчанию. Секреты в `.env` не коммитьте (файл должен быть в `.gitignore`).

## Готовность сервиса: healthcheck и depends_on

```yaml
services:
  db:
    image: postgres:17-alpine
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U postgres"]
      interval: 5s
      retries: 10
  app:
    image: learn/app:1
    depends_on:
      db:
        condition: service_healthy
```

Короткая форма `depends_on: [db]` задаёт только порядок запуска. Форма с `condition: service_healthy` ждёт, пока проверка здоровья `db` пройдёт.

## Профили и override-файлы

- `profiles: [debug]` у сервиса: он запускается только с `docker compose --profile debug up`.
- Файл `compose.override.yaml` рядом с `compose.yaml` Compose читает автоматически и сливает с основным: удобно для настроек разработки.
- Несколько файлов: `docker compose -f compose.yaml -f compose.prod.yaml up`.

## Сборка образа в Compose

```yaml
services:
  app:
    build: .
```

`docker compose up --build` пересоберёт образ по Dockerfile из текущей папки (см. [модуль 03](../03-dockerfile/basics.ru.md)).

## Лучшие практики

- Имя проекта задавайте явно (`name:`).
- Порты наружу — только у точек входа; базы — во внутренней сети.
- `healthcheck` + `condition: service_healthy` для баз данных.
- Конфигурацию — в переменные, секреты — вне репозитория.
- Версии образов фиксируйте.

## Частые ошибки

- ❌ Короткий `depends_on` вместо ожидания готовности → ✅ `service_healthy`.
- ❌ `.env` с секретами в репозитории → ✅ `.gitignore`.
- ❌ Порт хоста занят → ✅ другой порт или переменная `WEB_PORT`.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [Interpolation — Compose file reference](https://docs.docker.com/reference/compose-file/interpolation/)
- [depends_on — Compose file reference](https://docs.docker.com/reference/compose-file/services/#depends_on)
- [Profiles — Docker Docs](https://docs.docker.com/compose/how-tos/profiles/)
- [Merge — Docker Docs](https://docs.docker.com/compose/how-tos/multiple-compose-files/merge/)
