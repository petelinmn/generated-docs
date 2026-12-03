---
title: "Docker Compose: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 06-compose
part: 1
tags: [docker,docker-compose,compose-file,services,multi-container]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Docker Compose: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на модули [04](../04-volumes-and-data/basics.ru.md) и [05](../05-networking/basics.ru.md). Версия: Docker Compose 5.3. Вывод — из реального запуска; строки прогресса («Creating», «Starting») убраны, оставлены итоговые состояния.

## Файл compose.yaml

```yaml
name: learn-compose
services:
  web:
    image: nginx:1.27-alpine
    ports:
      - "18082:80"
    volumes:
      - data:/usr/share/nginx/html
    depends_on:
      - writer
  writer:
    image: alpine:3.20
    command: sh -c "echo 'hello from compose' > /data/index.html && sleep 300"
    volumes:
      - data:/data
volumes:
  data:
```

- `name` — имя проекта (иначе берётся имя папки).
- `web` использует образ `nginx`, публикует порт `18082` и подключает том `data` к папке со страницами.
- `writer` пишет страницу в тот же том и остаётся жить (`sleep 300`).
- `depends_on` запускает `writer` до `web`.

## Жизненный цикл проекта

```console
$ docker compose up -d
 Network learn-compose_default Created
 Volume learn-compose_data Created
 Container learn-compose-writer-1 Started
 Container learn-compose-web-1 Started
$ docker compose ps --format '{{.Service}} {{.State}}'
web running
writer running
$ curl -s http://localhost:18082
hello from compose
$ docker compose exec web ls /usr/share/nginx/html
50x.html
index.html
$ docker compose config --services
web
writer
$ docker compose down -v
 Container learn-compose-web-1 Removed
 Container learn-compose-writer-1 Removed
 Network learn-compose_default Removed
 Volume learn-compose_data Removed
$ docker ps -a --filter label=com.docker.compose.project=learn-compose -q | wc -l
0
```

- `up -d` создаёт сеть `learn-compose_default`, том `learn-compose_data` и контейнеры `learn-compose-<сервис>-1`.
- Страницу, записанную сервисом `writer`, отдаёт `web`: том общий.
- `down -v` удаляет контейнеры, сеть и (из-за `-v`) тома. Без `-v` тома остаются.

## Основные команды

| Команда | Что делает |
|---|---|
| `docker compose up -d` | создать и запустить проект в фоне |
| `docker compose ps` | сервисы проекта |
| `docker compose logs [сервис]` | логи |
| `docker compose exec сервис команда` | команда в работающем сервисе |
| `docker compose stop` / `start` | остановить / запустить без удаления |
| `docker compose down [-v]` | удалить контейнеры и сети (с `-v` и тома) |
| `docker compose config` | показать итоговую конфигурацию |

## Типичные ошибки новичков

- ❌ Использовать устаревшую команду `docker-compose` → ✅ `docker compose`.
- ❌ Ждать, что `depends_on` дождётся готовности базы → ✅ нужен `healthcheck` (см. продвинутый уровень).
- ❌ Забыть `-v` и удивляться, что данные остались → ✅ `down -v` удаляет тома.
- ❌ Обращаться между сервисами по `localhost` → ✅ по имени сервиса.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [05 · Сети](../05-networking/basics.ru.md), [04 · Тома и данные](../04-volumes-and-data/basics.ru.md)

## Источники

- [Docker Compose overview — Docker Docs](https://docs.docker.com/compose/)
- [Compose file reference — Docker Docs](https://docs.docker.com/reference/compose-file/)
- [docker compose up — Docker Docs](https://docs.docker.com/reference/cli/docker/compose/up/)
