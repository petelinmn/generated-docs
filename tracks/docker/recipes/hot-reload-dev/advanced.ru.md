---
title: "Разработка с горячей перезагрузкой: продвинутая теория"
lang: ru
track: docker
kind: recipe
doc: advanced
slug: hot-reload-dev
part: 2
tags: [docker,docker-compose,compose-watch,bind-mount,hot-reload,flask,development]
versions: "Docker 29.6 and Compose v5, python:3.12-slim, Flask 3"
status: draft
updated: 2026-12-05
---

# Разработка с горячей перезагрузкой: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md). Версия: Docker 29.6, Compose v5.

## Compose Watch

Вместо монтирования Compose Watch следит за файлами на хосте и применяет правила: `sync` копирует файл в контейнер, `rebuild` пересобирает образ при изменении зависимостей:

`compose.yaml`:

```yaml
services:
  web:
    build: .
    command: flask --app app run --host 0.0.0.0 --port 8000 --debug
    ports:
      - "18132:8000"
    develop:
      watch:
        - action: sync
          path: ./app.py
          target: /app/app.py
        - action: rebuild
          path: requirements.txt
```

Команда `docker compose watch` запускается в отдельном терминале (в примере — в фоне); правка файла доходит до контейнера, и Flask перезагружается:

```console
$ docker compose -p learn-rhr2 up -d --build --wait 2>&1 | tail -0; true
$ for i in $(seq 1 30); do curl -sf localhost:18132/ >/dev/null && break; sleep 0.5; done; curl -s localhost:18132/
{
  "version": "v1"
}
$ (docker compose -p learn-rhr2 watch > watch.log 2>&1 &) ; sleep 6; sed -i 's/v1/v2/' app.py; sleep 6; curl -s localhost:18132/
{
  "version": "v2"
}
```

Файл внутри контейнера содержит новую версию:

```console
$ docker compose -p learn-rhr2 exec -T web grep version app.py
    return {"version": "v2"}
```

## Bind mount или Compose Watch

| Свойство | Bind mount | Compose Watch |
|---|---|---|
| Как попадает файл | прямое монтирование | копирование по событию |
| Зависимости | нужна пересборка вручную | правило `rebuild` |
| Файлы контейнера | видны хосту | копии, хост не затрагивается |
| Скорость на Windows/macOS | может быть ниже | события и копирование |

## Частые ошибки

- **Монтировать весь каталог поверх кода образа:** затеняет файлы образа (`node_modules`, `.venv`).
- **Нет перезагрузки в приложении:** файл обновлён, а процесс использует старый код.
- **Отладочный режим в продакшене:** раскрывает интерпретатор и стеки ошибок.
- **Забыть `rebuild` для `requirements.txt`:** новые зависимости не установятся.
- **Права на файлы:** контейнер без доступа к монтируемому не стартует.

> ⚠️ Проверить: действия `restart` и `sync+restart`, поле `ignore` и поведение Compose Watch при удалении файлов — по документации Compose; здесь не запускались.

## Связанные материалы

- [Базовый уровень](basics.ru.md)
- [Экспертный уровень](expert.ru.md)
- [06 · Docker Compose](../../modules/06-compose/overview.ru.md)

## Источники

- [Docker Compose: Use Compose Watch](https://docs.docker.com/compose/how-tos/file-watch/)
- [Docker Compose: develop](https://docs.docker.com/reference/compose-file/develop/)
- [Docker: Bind mounts](https://docs.docker.com/engine/storage/bind-mounts/)
