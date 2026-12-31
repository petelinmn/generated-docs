---
title: "13 · Развёртывание"
lang: ru
track: django
kind: module
doc: overview
slug: 13-deployment
part: 3
levels: [1, 2, 3, 4]
tags: [django, deployment, wsgi, asgi, static-files, docker, zero-downtime]
versions: "Django 6.1, Gunicorn 27, WhiteNoise 6.12; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 13 · Развёртывание

🌐 **Русский** · [English](overview.en.md)

> В production Django работает под сервером приложений, берёт настройки из окружения, отдаёт заранее собранную статику и обновляется так, чтобы старая и новая версии могли работать одновременно.

## Коротко

Модуль запускает проект под Gunicorn, раздаёт статику через WhiteNoise, проверяет мягкую остановку и разбирает SQL миграций, которые не ломают работающий сайт.

## Ключевые идеи

- `runserver` — только для разработки.
- Секреты приходят из окружения, без них проект не стартует.
- Имена файлов статики содержат хеш, поэтому кэшируются навсегда.
- При остановке начатые запросы завершаются.
- Миграция должна подходить и старому, и новому коду.

## Минимальный пример

```bash
export DJANGO_SETTINGS_MODULE=config.settings DJANGO_SECRET_KEY=only-for-experiments DJANGO_ALLOWED_HOSTS=127.0.0.1
django-admin collectstatic --noinput
gunicorn config.wsgi --bind 127.0.0.1:8123 --workers 2 --log-level warning &
server=$!
until curl -sf -o /dev/null http://127.0.0.1:8123/health/; do sleep 0.2; done  # wait until it is ready
curl -s http://127.0.0.1:8123/; echo
curl -s http://127.0.0.1:8123/health/; echo
style=$(curl -s http://127.0.0.1:8123/ | grep -o '/static[^"]*')
curl -sI http://127.0.0.1:8123$style | grep -iE "^HTTP|cache-control"
curl -s -o /dev/null -w "%{http_code}\n" -H "Host: evil.example" http://127.0.0.1:8123/
kill $server
```

```text
1 static file copied to '/app/staticfiles', 1 post-processed.
<link rel="stylesheet" href="/static/shop/style.79543fb40ab5.css">
{"status": "ok"}
HTTP/1.1 200 OK
Cache-Control: max-age=315360000, public, immutable
400
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| обычный сайт | Gunicorn (WSGI) |
| потоки событий, WebSocket | Uvicorn (ASGI) |
| один сервер | systemd и nginx |
| много серверов, частые выпуски | образ Docker и оркестратор |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | настройки из окружения, статика, Gunicorn, проверка здоровья |
| [2. Продвинутая теория](advanced.ru.md) | мягкая остановка, миграции без простоя, образ Docker, порядок выпуска |
| [3. Экспертная теория](expert.ru.md) | виды процессов, подбор числа, журналы, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn django 13-deployment level 5` |
| 6. Тесты | пока не создан — `/learn django 13-deployment level 6` |

## Связанные материалы

- [Безопасность](../10-security/overview.ru.md)
- [Модели и миграции](../03-models-and-migrations/overview.ru.md)
- [Многоэтапная сборка](../../../docker/modules/07-multi-stage-and-buildkit/overview.ru.md)
- [Стратегии развёртывания](../../../cicd/modules/11-deployment-strategies/overview.ru.md)
- [13 · Эксплуатация (FastAPI)](../../../fastapi/modules/13-production/overview.ru.md)
