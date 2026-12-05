---
title: "Приложение с базой данных в Compose: продвинутая теория"
lang: ru
track: docker
kind: recipe
doc: advanced
slug: compose-app-with-db
part: 2
tags: [docker,docker-compose,postgresql,healthcheck,depends-on,volumes,flask]
versions: "Docker 29.6 and Compose v5, postgres:17-alpine, python:3.12-slim, Flask 3, psycopg 3"
status: draft
updated: 2026-12-05
---

# Приложение с базой данных в Compose: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md). Версия: Docker 29.6, Compose v5, `postgres:17-alpine`.

## Сброс состояния

`down -v` удаляет и том: следующий запуск начинается с пустой базы, и счётчик снова равен 1:

```console
$ docker compose -p learn-rdb down -v 2>&1 | tail -0; true
$ docker volume ls --format '{{.Name}}' | grep -c learn-rdb || true
0
$ docker compose -p learn-rdb up -d --wait 2>&1 | tail -0; true
$ curl -s localhost:18111/
{"hits":1}
```

## Состояние внутри базы

Данные можно посмотреть клиентом внутри контейнера базы:

```console
$ docker compose -p learn-rdb exec -T db psql -U postgres -d app -c 'SELECT * FROM hits'
 id | n 
----+---
  1 | 1
(1 row)
```

## Частые ошибки

- **`depends_on` без `condition: service_healthy`:** контейнер базы запущен, но база ещё не принимает соединения, приложение падает при старте.
- **Данные без тома:** вместе с контейнером пропадают.
- **Публикация порта `5432` наружу:** база становится доступной снаружи без надобности.
- **Пароль в репозитории:** значение в файле — только для локального стенда.
- **Смена версии образа базы на существующем томе:** мажорная версия PostgreSQL несовместима с данными прежней.
- **Создание таблиц при импорте приложения без повторяемости:** используйте `IF NOT EXISTS` или миграции.

## Связанные материалы

- [Базовый уровень](basics.ru.md)
- [Экспертный уровень](expert.ru.md)
- [09 · Compose на практике](../../modules/09-compose-in-practice/overview.ru.md)

## Источники

- [Docker Compose: healthcheck](https://docs.docker.com/reference/compose-file/services/#healthcheck)
- [Docker: Volumes](https://docs.docker.com/engine/storage/volumes/)
- [PostgreSQL: pg_isready](https://www.postgresql.org/docs/current/app-pg-isready.html)
