---
title: "Приложение с базой данных в Compose: экспертная теория"
lang: ru
track: docker
kind: recipe
doc: expert
slug: compose-app-with-db
part: 2
tags: [docker,docker-compose,postgresql,healthcheck,depends-on,volumes,flask]
versions: "Docker 29.6 and Compose v5, postgres:17-alpine, python:3.12-slim, Flask 3, psycopg 3"
status: draft
updated: 2026-12-05
---

# Приложение с базой данных в Compose: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовый](basics.ru.md) и [продвинутый уровни](advanced.ru.md). Версия: Docker 29.6, Compose v5, `postgres:17-alpine`.

## Справочник

| Элемент | Назначение | Проверено |
|---|---|---|
| именованный том `pgdata` | данные переживают `down` | да |
| `healthcheck` с `pg_isready` | готовность базы | да |
| `depends_on.condition: service_healthy` | порядок запуска | да |
| `up --wait` | ожидание `healthy` | да |
| `down` / `down -v` | сохранить или удалить том | да |
| имя проекта `-p` | изоляция стендов | да |
| `exec -T db psql` | клиент в контейнере | да |
| `docker-entrypoint-initdb.d` | начальные SQL-скрипты | не запускалось |
| секреты Compose (`secrets`), `POSTGRES_PASSWORD_FILE` | пароль не в `environment` | не запускалось |
| `restart` и ресурсы | устойчивость | не запускалось |

> ⚠️ Проверить: инициализация через `/docker-entrypoint-initdb.d`, секреты Compose и `POSTGRES_PASSWORD_FILE`, политики `restart` — по документации образа postgres и Compose; здесь не запускались.

## Внутреннее устройство

Compose создаёт для проекта сеть, в которой сервисы доступны по имени (`db`). Том монтируется в `/var/lib/postgresql/data`: при первом запуске образ инициализирует там кластер, при следующих — использует готовые данные (поэтому `POSTGRES_PASSWORD` действует только при первой инициализации). Состояние `healthy` назначает демон Docker по результату команды `healthcheck`.

## Подвохи

- **Смена пароля в `environment` на существующем томе не действует:** пароль задаётся при инициализации; для смены — SQL или пересоздание тома.
- **`depends_on` не ждёт «готовности приложения базы» без `condition`:** только запуск контейнера.
- **Мажорное обновление PostgreSQL** требует миграции данных; смена тега образа недостаточна.
- **Один том на два стенда:** используйте разные имена проектов.
- **Порт 5432 хоста уже занят:** публикуйте на свободный порт или не публикуйте.

## Компромиссы и альтернативы

- **Контейнер с базой или управляемая база:** контейнер удобен для разработки; в продакшене важны резервные копии и обновления.
- **Миграции или `CREATE TABLE IF NOT EXISTS`:** миграции управляют схемой, простой вариант годится для демонстрации.
- **Compose или Kubernetes:** Compose проще для одной машины, Kubernetes — для кластера.

> ⚠️ Проверить: сравнение с управляемыми базами и инструментами миграций (Alembic, Flyway) — по их документации; не запускалось.

## Вопросы с собеседований

<details><summary>1. Как приложение находит базу в Compose?</summary>

По имени сервиса (`db`): Compose создаёт сеть проекта с DNS-именами сервисов.

→ [основы](basics.ru.md#файлы)

</details>

<details><summary>2. Зачем `healthcheck` у базы?</summary>

Процесс базы стартует раньше, чем она принимает соединения; `pg_isready` определяет реальную готовность.

→ [основы](basics.ru.md#запуск)

</details>

<details><summary>3. Что делает `depends_on` с `condition: service_healthy`?</summary>

Запускает приложение только после того, как база стала `healthy`.

→ [основы](basics.ru.md#запуск)

</details>

<details><summary>4. Что делает `up --wait`?</summary>

Дожидается, пока сервисы запустятся и станут `healthy`.

→ [основы](basics.ru.md#запуск)

</details>

<details><summary>5. Что сохраняется после `docker compose down`?</summary>

Именованные тома: данные базы остаются.

→ [основы](basics.ru.md#что-происходит-с-данными)

</details>

<details><summary>6. Как полностью сбросить состояние?</summary>

`docker compose down -v`: удаляет и тома.

→ [продвинутый уровень](advanced.ru.md#сброс-состояния)

</details>

<details><summary>7. Что будет без `condition: service_healthy`?</summary>

Приложение стартует сразу после запуска контейнера базы и может упасть из-за отказа в соединении.

→ [продвинутый уровень](advanced.ru.md#частые-ошибки)

</details>

<details><summary>8. Почему смена `POSTGRES_PASSWORD` не действует?</summary>

Пароль применяется при первой инициализации кластера в томе; дальше используются сохранённые данные.

→ [экспертный уровень](expert.ru.md#подвохи)

</details>

<details><summary>9. Что нужно при обновлении мажорной версии PostgreSQL?</summary>

Миграция данных (дамп и восстановление или `pg_upgrade`); смены тега образа недостаточно.

→ [экспертный уровень](expert.ru.md#подвохи)

</details>

<details><summary>10. Как запустить два изолированных стенда?</summary>

Разные имена проектов (`-p`) и порты.

→ [экспертный уровень](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Продвинутый уровень](advanced.ru.md)
- [04 · Тома и данные](../../modules/04-volumes-and-data/overview.ru.md)
- [09 · Compose на практике](../../modules/09-compose-in-practice/overview.ru.md)

## Источники

- [Docker Compose: Compose file reference](https://docs.docker.com/reference/compose-file/)
- [Docker Hub: postgres — environment variables](https://hub.docker.com/_/postgres)
- [Docker: Volumes](https://docs.docker.com/engine/storage/volumes/)
