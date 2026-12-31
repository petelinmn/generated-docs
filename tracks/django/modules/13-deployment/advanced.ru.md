---
title: "13 · Развёртывание: продвинутая теория"
lang: ru
track: django
kind: module
doc: advanced
slug: 13-deployment
part: 3
tags: [django, deployment, wsgi, asgi, static-files, docker, zero-downtime]
versions: "Django 6.1, Gunicorn 27, WhiteNoise 6.12; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 13 · Развёртывание: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [миграции](../03-models-and-migrations/advanced.ru.md) · **Время:** ~1 ч

## Мягкая остановка

При каждом выпуске платформа останавливает старые процессы. Что будет с заказом, который как раз сохраняется?

```bash
export DJANGO_SECRET_KEY=only-for-experiments DJANGO_ALLOWED_HOSTS=127.0.0.1
gunicorn config.wsgi --bind 127.0.0.1:8124 --log-level warning &
server=$!
until curl -sf -o /dev/null http://127.0.0.1:8124/health/; do sleep 0.2; done  # wait until it is ready
curl -s http://127.0.0.1:8124/slow/ &
client=$!
sleep 0.5
kill -TERM $server  # the platform asks the server to stop in the middle of a request
sleep 0.5
curl -s http://127.0.0.1:8124/health/ || echo "new requests are refused"
wait $client  # the answer to the first request
```

```text
order saved
new requests are refused
```

Цикл `until` ждёт готовности: до неё процесс ещё загружает код. Получив `SIGTERM`, Gunicorn перестал принимать новые запросы, но дождался начатого. Ждёт он `--graceful-timeout`, по умолчанию 30 с. Платформа должна ждать не меньше, прежде чем убить процесс.

## Миграции без простоя

Во время выпуска недолго работают обе версии кода, а база у них одна. Вторая миграция добавляет два столбца разными способами:

```python
from django.db import migrations, models


class Migration(migrations.Migration):
    dependencies = [("shop", "0001_initial")]
    operations = [
        migrations.AddField("order", "source", models.CharField(max_length=10, default="site")),
        migrations.AddField("order", "city", models.CharField(max_length=30, db_default="Kazan")),
    ]
```

Третья создаёт индекс:

```python
from django.contrib.postgres.operations import AddIndexConcurrently
from django.db import migrations, models


class Migration(migrations.Migration):
    atomic = False
    dependencies = [("shop", "0002_source")]
    operations = [AddIndexConcurrently("order", models.Index(fields=["city"], name="order_city"))]
```

```bash
export DJANGO_SETTINGS_MODULE=settings PYTHONPATH=.
django-admin sqlmigrate shop 0002
django-admin sqlmigrate shop 0003
```

```text
BEGIN;
--
-- Add field source to order
--
ALTER TABLE "shop_order" ADD COLUMN "source" varchar(10) DEFAULT 'site' NOT NULL;
ALTER TABLE "shop_order" ALTER COLUMN "source" DROP DEFAULT;
--
-- Add field city to order
--
ALTER TABLE "shop_order" ADD COLUMN "city" varchar(30) DEFAULT 'Kazan' NOT NULL;
COMMIT;
--
-- Concurrently create index order_city on field(s) city of model order
--
CREATE INDEX CONCURRENTLY "order_city" ON "shop_order" ("city");
```

Разбор:

- Для `default` Django ставит значение по умолчанию и **тут же убирает** его: оно живёт только в Python. Старый код, не знающий о `source`, при вставке получит ошибку `NOT NULL`.
- `db_default` остаётся в базе: старый код продолжает работать.
- `CONCURRENTLY` строит индекс, не блокируя запись. Он невозможен внутри транзакции, поэтому `atomic = False`.

Любое несовместимое изменение делят на шаги — «расширить, перенести, сузить»:

| Нужно | Выпуск 1 | Выпуск 2 | Выпуск 3 |
|---|---|---|---|
| удалить столбец | убрать из кода, столбец допускает `NULL` | удалить столбец | |
| переименовать | добавить новый, писать в оба | перенести данные, читать новый | удалить старый |

## Образ Docker

```dockerfile
FROM python:3.13-slim AS build
WORKDIR /app
COPY requirements.txt .
RUN pip wheel --no-cache-dir --wheel-dir /wheels -r requirements.txt

FROM python:3.13-slim
ENV PYTHONUNBUFFERED=1 DJANGO_SETTINGS_MODULE=config.settings
WORKDIR /app
COPY --from=build /wheels /wheels
RUN pip install --no-cache-dir /wheels/* && rm -r /wheels
COPY . .
RUN DJANGO_SECRET_KEY=build-only python -m django collectstatic --noinput
RUN useradd --no-create-home app
USER app
EXPOSE 8000
CMD ["gunicorn", "config.wsgi", "--bind", "0.0.0.0:8000", "--workers", "3"]
```

> ⚠️ Проверить: образ в модуле не собирался.

- Сначала зависимости, потом код: слой с пакетами не пересобирается при каждой правке.
- Статика собирается при сборке образа; ключ для этого шага ненастоящий.
- Процесс работает не от root. `CMD` в форме списка нужен, чтобы `SIGTERM` дошёл до Gunicorn, а не до оболочки.

## Порядок выпуска

1. тесты, `check --deploy`, `makemigrations --check`;
2. сборка образа;
3. миграции — **одной** отдельной задачей, а не при старте каждого контейнера;
4. новые процессы, проверка `/health/`, затем остановка старых;
5. перезапуск обработчиков задач.

## Связанные материалы

- [Безопасность](../10-security/overview.ru.md)
- [Модели и миграции](../03-models-and-migrations/overview.ru.md)
- [Многоэтапная сборка](../../../docker/modules/07-multi-stage-and-buildkit/overview.ru.md)
- [Стратегии развёртывания](../../../cicd/modules/11-deployment-strategies/overview.ru.md)

## Источники

- [Gunicorn: signal handling](https://docs.gunicorn.org/en/stable/signals.html)
- [Django: db_default](https://docs.djangoproject.com/en/6.1/ref/models/fields/#db-default)
- [Django: AddIndexConcurrently](https://docs.djangoproject.com/en/6.1/ref/contrib/postgres/operations/#concurrent-index-operations)
