---
title: "Compose на практике: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 09-compose-in-practice
part: 2
tags: [docker,docker-compose,healthcheck,profiles,env-file,override]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Compose на практике: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 06](../06-compose/basics.ru.md). Вывод — из реального запуска (Docker Compose 5.3).

## Проект с проверкой здоровья, переменными и профилем

```yaml
name: learn-prac
services:
  api:
    image: nginx:1.27-alpine
    ports:
      - "${API_PORT:-18090}:80"
    healthcheck:
      test: ["CMD", "wget", "-q", "-O", "/dev/null", "http://localhost/"]
      interval: 2s
      retries: 10
  client:
    image: alpine:3.20
    command: sh -c "wget -qO- http://api | head -1; echo GREETING=$$GREETING"
    environment:
      GREETING: ${GREETING:-hello}
    depends_on:
      api:
        condition: service_healthy
  debug:
    image: alpine:3.20
    command: sleep 300
    profiles: ["debug"]
```

- `api` — nginx с проверкой здоровья: `wget` по `localhost` каждые 2 с, до 10 попыток.
- `client` ждёт, пока `api` станет здоровым, затем печатает первую строку ответа и значение `GREETING`. `$$` — экранирование: Compose не подставляет переменную, а передаёт `$GREETING` оболочке контейнера.
- `debug` относится к профилю `debug` и по умолчанию не запускается.

Рядом лежат два файла:

```text
# .env
GREETING=from-env-file
```

```yaml
# compose.override.yaml
services:
  api:
    environment:
      MODE: dev
```

## Запуск и результаты

```console
$ docker compose config --services   # debug profile is off
api
client
$ docker compose --profile debug config --services
api
client
debug
$ docker compose up -d client   # starts api first, waits for healthy
$ docker compose ps -a --format '{{.Service}} {{.State}} {{.Health}}'
api running healthy
client exited
$ docker compose logs --no-log-prefix client
<!DOCTYPE html>
GREETING=from-env-file
$ docker compose config | grep -A1 environment   # .env and override merged
    environment:
      MODE: dev
    healthcheck:
--
    environment:
      GREETING: from-env-file
    image: alpine:3.20
$ GREETING=shell docker compose up -d --force-recreate client; logs
GREETING=shell
```

- Профиль `debug` выключен: `config --services` не показывает `debug`; с `--profile debug` он появляется.
- `up -d client` сначала запустил `api`, дождался статуса `healthy`, затем выполнил `client`; тот завершился (`exited`) — это команда-однократка.
- Значение `GREETING` пришло из `.env`; `compose.override.yaml` добавил `MODE: dev` в `api` (виден в `config`).
- Переменная окружения оболочки (`GREETING=shell`) перекрыла `.env`.

## Типичные ошибки новичков

- ❌ `depends_on` без условия при зависимости от готовности → ✅ `service_healthy`.
- ❌ Одиночный `$` в `command` → ✅ `$$`, если подстановка нужна внутри контейнера.
- ❌ Ожидать, что `.env` перекроет переменную оболочки → ✅ приоритет у оболочки.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [06 · Docker Compose](../06-compose/advanced.ru.md)

## Источники

- [Environment variables precedence — Docker Docs](https://docs.docker.com/compose/how-tos/environment-variables/envvars-precedence/)
- [Control startup order — Docker Docs](https://docs.docker.com/compose/how-tos/startup-order/)
- [Profiles — Docker Docs](https://docs.docker.com/compose/how-tos/profiles/)
