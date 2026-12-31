---
title: "13 · Deployment: advanced"
lang: en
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

# 13 · Deployment: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [migrations](../03-models-and-migrations/advanced.en.md) · **Time:** ~1 h

## A graceful stop

At every release the platform stops the old processes. What happens to an order that is just being saved?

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

The `until` loop waits for readiness: before it the process is still loading the code. Having received `SIGTERM`, Gunicorn stopped accepting new requests but waited for the one started. It waits for `--graceful-timeout`, 30 s by default. The platform must wait no less before killing the process.

## Migrations without downtime

During a release both versions of the code work for a short time, while they have one database. The second migration adds two columns in different ways:

```python
from django.db import migrations, models


class Migration(migrations.Migration):
    dependencies = [("shop", "0001_initial")]
    operations = [
        migrations.AddField("order", "source", models.CharField(max_length=10, default="site")),
        migrations.AddField("order", "city", models.CharField(max_length=30, db_default="Kazan")),
    ]
```

The third creates an index:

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

Walkthrough:

- For `default` Django sets a default value and **removes it right away**: it lives only in Python. Old code that does not know about `source` gets a `NOT NULL` error on insertion.
- `db_default` stays in the database: old code goes on working.
- `CONCURRENTLY` builds an index without blocking writes. It is impossible inside a transaction, hence `atomic = False`.

Any incompatible change is divided into steps, "expand, migrate, contract":

| Needed | Release 1 | Release 2 | Release 3 |
|---|---|---|---|
| remove a column | remove from the code, the column allows `NULL` | remove the column | |
| rename | add a new one, write to both | move the data, read the new one | remove the old one |

## A Docker image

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

> ⚠️ Verify: the image was not built in the module.

- Dependencies first, then the code: the layer with packages is not rebuilt at every edit.
- Static files are collected when the image is built; the key for this step is not real.
- The process does not run as root. `CMD` as a list is needed so that `SIGTERM` reaches Gunicorn and not a shell.

## The order of a release

1. tests, `check --deploy`, `makemigrations --check`;
2. building the image;
3. migrations as **one** separate job and not at the start of every container;
4. new processes, checking `/health/`, then stopping the old ones;
5. restarting the task workers.

## Related materials

- [Security](../10-security/overview.en.md)
- [Models and migrations](../03-models-and-migrations/overview.en.md)
- [Multi-stage builds](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md)
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md)

## Sources

- [Gunicorn: signal handling](https://docs.gunicorn.org/en/stable/signals.html)
- [Django: db_default](https://docs.djangoproject.com/en/6.1/ref/models/fields/#db-default)
- [Django: AddIndexConcurrently](https://docs.djangoproject.com/en/6.1/ref/contrib/postgres/operations/#concurrent-index-operations)
