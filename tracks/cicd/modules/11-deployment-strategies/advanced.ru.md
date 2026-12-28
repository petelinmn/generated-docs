---
title: "Стратегии развёртывания: продвинутая теория"
lang: ru
track: cicd
kind: module
doc: advanced
slug: 11-deployment-strategies
part: 2
tags: [cd,deployment-strategies,blue-green,canary,rolling-update,feature-flags,database-migrations,rollback]
versions: "GitHub Actions, nginx 1.27, Kubernetes Deployment, Argo Rollouts 1.10, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Стратегии развёртывания: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`. Шаги «deploy» в workflow — `echo`-заглушки: реальная команда зависит от платформы (kubectl, Argo Rollouts, API облака).

## Автоматический анализ канарейки

Решение принимает скрипт: он сравнивает долю ошибок канарейки с базовой версией (baseline) и падает, если канарейка хуже. В реальной системе числа приходят из мониторинга (Prometheus, Datadog); здесь — из файла.

```python
# scripts/canary_check.py
"""Compare canary and baseline error rates; exit 1 if the canary is worse."""
import json
import sys

MIN_REQUESTS = 500     # too few requests -> no decision
MAX_RATIO = 2.0        # canary may be at most 2x worse than baseline
ABS_LIMIT = 0.01       # and never above 1% errors


def verdict(canary, baseline):
    if canary["requests"] < MIN_REQUESTS:
        return False, f"not enough traffic: {canary['requests']} < {MIN_REQUESTS}"
    c = canary["errors"] / canary["requests"]
    b = baseline["errors"] / baseline["requests"]
    ok = c <= ABS_LIMIT and c <= max(b, 0.001) * MAX_RATIO
    return ok, f"canary {c:.2%} vs baseline {b:.2%}"


if __name__ == "__main__":
    data = json.load(open(sys.argv[1]))
    ok, reason = verdict(data["canary"], data["baseline"])
    print(("PROMOTE: " if ok else "ROLLBACK: ") + reason)
    sys.exit(0 if ok else 1)
```

```text
// metrics/good.json
{"canary": {"requests": 1200, "errors": 3}, "baseline": {"requests": 10800, "errors": 22}}
// metrics/bad.json
{"canary": {"requests": 1200, "errors": 31}, "baseline": {"requests": 10800, "errors": 22}}
```

Workflow: канарейка → анализ → продвижение или откат.

```yaml
name: Canary deploy
on:
  workflow_dispatch:
    inputs:
      metrics:
        description: "Metrics file the analysis reads (stands in for a monitoring query)"
        default: metrics/good.json
concurrency:
  group: deploy-production
  cancel-in-progress: false
permissions:
  contents: read
jobs:
  canary:
    runs-on: ubuntu-latest
    environment: production
    steps:
      - run: echo "deploy v2 to 10% of traffic"
  analyze:
    needs: canary
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: echo "watching the canary for 15 minutes"
      - run: python3 scripts/canary_check.py "$METRICS"
        env:
          METRICS: ${{ inputs.metrics }}
  promote:
    needs: analyze
    runs-on: ubuntu-latest
    environment: production
    steps:
      - run: echo "shift 100% of traffic to v2"
  rollback:
    needs: analyze
    if: failure()
    runs-on: ubuntu-latest
    environment: production
    steps:
      - run: echo "send 100% of traffic back to v1"
```

```console
$ act workflow_dispatch -e in.json          # {"inputs": {"metrics": "metrics/good.json"}}
[Canary deploy/canary]   | deploy v2 to 10% of traffic
[Canary deploy/analyze]   | PROMOTE: canary 0.25% vs baseline 0.20%
[Canary deploy/analyze] 🏁  Job succeeded
[Canary deploy/promote ]   | shift 100% of traffic to v2
[Canary deploy/promote ] 🏁  Job succeeded

$ act workflow_dispatch -e in.json          # {"inputs": {"metrics": "metrics/bad.json"}}
[Canary deploy/canary]   | deploy v2 to 10% of traffic
[Canary deploy/analyze]   | ROLLBACK: canary 2.58% vs baseline 0.20%
[Canary deploy/analyze]   ❌  Failure - Main python3 scripts/canary_check.py "$METRICS"
[Canary deploy/analyze] 🏁  Job failed
[Canary deploy/rollback]   | send 100% of traffic back to v1
[Canary deploy/rollback] 🏁  Job succeeded
```

- `rollback` с `if: failure()` запускается, только если упал предыдущий job; при успехе он пропускается, а `promote` — наоборот.
- `concurrency` без отмены: две выкладки в production не идут параллельно, вторая ждёт.
- `environment: production` у jobs, которые меняют трафик: на окружение вешают обязательных проверяющих ([06 · Секреты и окружения](../06-secrets-and-environments/advanced.ru.md)). В act защита окружений не работает.
- Вход `metrics` передаётся через `env`, а не подставляется в скрипт.

## Feature flags

Флаг — условие в коде, которое включает функцию без новой выкладки. Процентная раскатка должна быть **стабильной**: пользователь, получивший функцию при 10%, не теряет её при 50%.

```python
# flags.py
"""Percentage rollout: a user stays in the same bucket as the percentage grows."""
import hashlib


def bucket(flag, user_id):
    digest = hashlib.sha256(f"{flag}:{user_id}".encode()).digest()
    return int.from_bytes(digest[:4], "big") % 100      # 0..99, stable per (flag, user)


def enabled(flag, user_id, percent):
    return bucket(flag, user_id) < percent


users = [f"user-{i}" for i in range(10_000)]
on_10 = {u for u in users if enabled("new-checkout", u, 10)}
on_50 = {u for u in users if enabled("new-checkout", u, 50)}
print(f"10%: {len(on_10)} users, 50%: {len(on_50)} users")
print(f"everyone from 10% still on at 50%: {on_10 <= on_50}")
print(f"user-42 -> bucket {bucket('new-checkout', 'user-42')}, other flag -> {bucket('dark-mode', 'user-42')}")
```

```console
$ python flags.py
10%: 1020 users, 50%: 4933 users
everyone from 10% still on at 50%: True
user-42 -> bucket 0, other flag -> 55
```

- Хеш от `флаг:пользователь` даёт стабильную корзину 0–99; рост процента только добавляет пользователей.
- Имя флага в хеше разводит корзины разных флагов: одни и те же 10% пользователей не получают все эксперименты сразу.
- Вместо самописного кода — сервис флагов (LaunchDarkly, Unleash, flagd) и стандартный API **OpenFeature** (инкубационный проект CNCF): приложение вызывает API, провайдер переводит вызов в конкретную систему.

## Миграции БД: expand и contract

При rolling update и канарейке старая и новая версии работают с **одной** базой. Переименование столбца `name` → `full_name`:

```python
# migrations.py
"""Rename users.name -> users.full_name while old and new app versions run side by side."""
import sqlite3


def app_v1(db):  # old version: knows only `name`
    db.execute("INSERT INTO users (name) VALUES ('v1 user')")
    return db.execute("SELECT name FROM users ORDER BY id").fetchall()


def app_v2(db):  # new version: writes both columns until the contract step, reads the new one
    db.execute("INSERT INTO users (name, full_name) VALUES ('v2 user', 'v2 user')")
    return db.execute("SELECT full_name FROM users ORDER BY id").fetchall()


def app_v3(db):  # after the contract step: only `full_name`
    db.execute("INSERT INTO users (full_name) VALUES ('v3 user')")
    return db.execute("SELECT full_name FROM users ORDER BY id").fetchall()


def try_app(label, app, db):
    try:
        print(f"  {label}: {app(db)}")
    except sqlite3.Error as e:
        print(f"  {label}: ERROR {e}")


def fresh():
    db = sqlite3.connect(":memory:")
    db.execute("CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT)")
    db.execute("INSERT INTO users (name) VALUES ('alice')")
    return db


print("big-bang: rename in one step, v1 pods still running")
db = fresh()
db.execute("ALTER TABLE users RENAME COLUMN name TO full_name")
try_app("v1", app_v1, db)

print("expand: add the new column and backfill")
db = fresh()
db.execute("ALTER TABLE users ADD COLUMN full_name TEXT")
db.execute("UPDATE users SET full_name = name WHERE full_name IS NULL")
try_app("v1", app_v1, db)
try_app("v2", app_v2, db)

print("migrate: v1 is gone; backfill rows v1 wrote during the rollout")
db.execute("UPDATE users SET full_name = name WHERE full_name IS NULL")
try_app("v2", app_v2, db)

print("contract: drop the old column")
db.execute("ALTER TABLE users DROP COLUMN name")
try_app("v2", app_v2, db)
try_app("v3", app_v3, db)
```

```console
$ python migrations.py
big-bang: rename in one step, v1 pods still running
  v1: ERROR table users has no column named name
expand: add the new column and backfill
  v1: [('alice',), ('v1 user',)]
  v2: [('alice',), (None,), ('v2 user',)]
migrate: v1 is gone; backfill rows v1 wrote during the rollout
  v2: [('alice',), ('v1 user',), ('v2 user',), ('v2 user',)]
contract: drop the old column
  v2: ERROR table users has no column named name
  v3: [('alice',), ('v1 user',), ('v2 user',), ('v2 user',), ('v3 user',)]
```

| Шаг | Схема | Код |
|---|---|---|
| Expand | добавить `full_name`, заполнить из `name` | v1 (старый) работает как раньше |
| Migrate | — | v2 пишет в оба столбца, читает новый; после выкладки — повторный backfill |
| Contract | удалить `name` | только после v3, который не трогает `name` |

Каждый шаг — отдельная выкладка, и после каждого возможен откат кода на одну версию назад.

## Продвижение по окружениям

Один и тот же артефакт (образ с тегом-дайджестом) проходит `staging → production`; пересобирать его для production нельзя — иначе в production попадёт не то, что проверили.

```yaml
jobs:
  build: …                       # pushes ghcr.io/example/shop@sha256:…
  staging:
    needs: build
    environment:
      name: staging
      url: https://staging.example.com
  production:
    needs: staging
    environment:
      name: production           # required reviewers, branch policy
      url: https://example.com
```

`url` окружения показывается в графе запуска и на странице Deployments. Правила защиты (до 6 проверяющих, таймер ожидания, ветки и теги) — в [06 · Секреты и окружения](../06-secrets-and-environments/advanced.ru.md).

## Argo Rollouts

В Kubernetes канарейку и blue-green делает контроллер Argo Rollouts: ресурс `Rollout` вместо `Deployment` с шагами стратегии.

```yaml
apiVersion: argoproj.io/v1alpha1
kind: Rollout
metadata:
  name: shop
spec:
  replicas: 10
  selector:
    matchLabels:
      app: shop
  template:
    metadata:
      labels:
        app: shop
    spec:
      containers:
        - name: shop
          image: ghcr.io/example/shop:2.0.0
  strategy:
    canary:
      steps:
        - setWeight: 10
        - pause: {duration: 15m}
        - setWeight: 50
        - pause: {}            # wait for a manual promote
        - setWeight: 100
```

- `setWeight` — доля новой версии; без настроенной маршрутизации трафика (ingress, service mesh) доля приблизительная — через соотношение реплик.
- `pause: {duration: 15m}` — пауза; `pause: {}` — до ручной команды `kubectl argo rollouts promote shop`.
- `analysis` с `AnalysisTemplate` делает то же, что `canary_check.py`, но внутри кластера: при неуспешном анализе rollout прерывается.
- Для blue-green — `strategy.blueGreen` с обязательным `activeService` и необязательным `previewService`.

YAML выше в кластере не применялся (нет свободного кластера с Argo Rollouts) — поля сверены с документацией Argo Rollouts 1.10.

## Best practices

- Откат автоматизирован и проверен так же, как выкладка.
- Метрики канарейки — несколько ключевых (ошибки, задержка), плюс абсолютные пороги SLO.
- Одна выкладка в окружение за раз (`concurrency`).
- Миграции обратно совместимы и выкатываются отдельно от кода.
- Release-флаги удаляются через неделю-две после полной раскатки.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [05 · Синтаксис workflow](../05-workflow-syntax/advanced.ru.md) — `concurrency`, условия jobs
- [Kubernetes: пробы и ресурсы](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md) — readiness перед получением трафика
- [System design: наблюдаемость и SLO](../../../system-design/modules/14-observability-and-slo/overview.ru.md)

## Источники

- [Argo Rollouts: Canary](https://argo-rollouts.readthedocs.io/en/stable/features/canary/)
- [Argo Rollouts: BlueGreen](https://argo-rollouts.readthedocs.io/en/stable/features/bluegreen/)
- [Martin Fowler: ParallelChange](https://martinfowler.com/bliki/ParallelChange.html)
- [OpenFeature: Introduction](https://openfeature.dev/docs/reference/intro)
- [GitHub Docs: Deployments and environments](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments)
- [Google SRE Workbook: Canarying releases](https://sre.google/workbook/canarying-releases/)
