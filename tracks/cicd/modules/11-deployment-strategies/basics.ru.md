---
title: "Стратегии развёртывания: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 11-deployment-strategies
part: 2
tags: [cd,deployment-strategies,blue-green,canary,rolling-update,feature-flags,database-migrations,rollback]
versions: "GitHub Actions, nginx 1.27, Kubernetes Deployment, Argo Rollouts 1.10, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Стратегии развёртывания: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [06 · Секреты и окружения](../06-secrets-and-environments/basics.ru.md). Примеры запускались на Docker 29 с образами `nginx:1.27-alpine` и `python:3.12-alpine`; контейнеры названы `learn-*`, прокси слушает свободный порт 18111. Вывод — из реальных запусков.

## О чём этот модуль

Собранную и проверенную версию нужно доставить пользователям так, чтобы сервис не останавливался, а плохой выпуск можно было быстро отменить. Способ доставки называется стратегией развёртывания. Модуль различает развёртывание (deployment) и релиз (release) и разбирает пересоздание (recreate), поэтапное обновление (rolling update), blue-green, канареечный выпуск (canary) и откат; сквозной сценарий на Python сравнивает их по простою, числу одновременных версий и охвату ошибки. Опирается на [модуль 10](../10-releases-and-versioning/basics.ru.md) (версия и тег выпуска) и [модуль 08](../08-containers-in-ci/basics.ru.md) (образ, который разворачивается); как это делает Kubernetes — в [модуле о Deployments](../../../kubernetes/modules/05-deployments/advanced.ru.md).

К концу модуля читатель умеет:

- различать развёртывание и релиз;
- назвать плюсы и минусы recreate, rolling, blue-green и canary;
- выбрать стратегию по требованиям к простою и риску;
- объяснить, как автоматический откат использует метрики.

## Развёртывание и релиз

- **Развёртывание (deployment)** — новая версия установлена и запущена на серверах.
- **Релиз (release)** — пользователи получили изменение.

Обычно это одно событие, но их можно развести: код выкатывается выключенным за флагом или получает 10% трафика. Стратегия развёртывания отвечает на три вопроса: будет ли простой, сколько версий работает одновременно и как быстро откатиться.

## Recreate и rolling update

| | Recreate | Rolling update |
|---|---|---|
| Как | остановить все старые копии, запустить новые | заменять копии порциями |
| Простой | да | нет |
| Две версии одновременно | нет | да, во время выкладки |
| Откат | новая выкладка старой версии | такой же rolling в обратную сторону |

В Kubernetes это `strategy.type` у Deployment: по умолчанию `RollingUpdate` с `maxSurge: 25%` (сколько подов сверх `replicas` можно создать) и `maxUnavailable: 25%` (сколько можно потерять). Новый под получает трафик, только когда проходит readiness probe. Подробно — в [Kubernetes: Deployments](../../../kubernetes/modules/05-deployments/advanced.ru.md).

## Стенд

Приложение отвечает своей версией:

```python
# app.py
import os
from http.server import BaseHTTPRequestHandler, HTTPServer

VERSION = os.environ["VERSION"]


class Handler(BaseHTTPRequestHandler):
    def do_GET(self):
        body = f"{VERSION}\n".encode()
        self.send_response(200)
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def log_message(self, *args):
        pass


HTTPServer(("", 8000), Handler).serve_forever()
```

Две копии (blue = 1.0, green = 2.0) за nginx:

```nginx
# proxy/default.conf
upstream app {
    server learn-app-blue:8000;
}
server {
    listen 80;
    location / {
        proxy_pass http://app;
    }
}
```

```bash
docker network create learn-bg
docker run -d --name learn-app-blue  --network learn-bg -e VERSION=1.0 -v "$PWD/app.py:/app.py:ro" python:3.12-alpine python /app.py
docker run -d --name learn-app-green --network learn-bg -e VERSION=2.0 -v "$PWD/app.py:/app.py:ro" python:3.12-alpine python /app.py
docker run -d --name learn-proxy --network learn-bg -p 18111:80 -v "$PWD/proxy:/etc/nginx/conf.d" nginx:1.27-alpine
curl -s localhost:18111        # 1.0
```

Скрипт нагрузки считает ответы по содержимому, `ERR` — неудачный запрос:

```bash
# load.sh
#!/usr/bin/env bash
# Send N requests and count answers by body; "ERR" means a failed request.
n=${1:-300}
for _ in $(seq "$n"); do
  curl -s --max-time 2 localhost:18111/ || echo ERR
done | sort | uniq -c
```

## Blue-green

Две одинаковые среды: одна (blue) обслуживает пользователей, во вторую (green) ставится новая версия. Когда green проверена, прокси или балансировщик переключает на неё весь трафик.

```bash
# switch.sh
#!/usr/bin/env bash
# Blue-green switch: smoke-test the idle color, then point the proxy at it.
set -euo pipefail
target=$1                                   # blue | green
conf=proxy/default.conf

docker exec learn-proxy wget -qO- "http://learn-app-$target:8000/" >/dev/null \
  || { echo "smoke test failed for $target, proxy unchanged"; exit 1; }

sed -i -E "s/learn-app-(blue|green)/learn-app-$target/" "$conf"
docker exec learn-proxy nginx -t -q
docker exec learn-proxy nginx -s reload
echo "proxy -> $target"
```

Переключение под нагрузкой — 400 запросов, в середине `switch.sh green`:

```console
$ (./load.sh 400 > load.out) & sleep 1; ./switch.sh green; wait; cat load.out
2026/12/04 07:57:16 [notice] 53#53: signal process started
proxy -> green
     62 1.0
    338 2.0
```

- Ни одного `ERR`: `nginx -s reload` запускает новые worker-процессы, а старые дообслуживают текущие запросы.
- Smoke test идёт напрямую в простаивающий цвет, а не через прокси — иначе он проверил бы старую версию.
- `nginx -t` проверяет конфигурацию до reload: сломанный конфиг не применится.

Откат — то же переключение обратно. Если новый цвет не отвечает, переключения не будет:

```console
$ ./switch.sh blue                       # rollback is the same switch
proxy -> blue
$ docker stop learn-app-green && ./switch.sh green; echo "exit=$?"
wget: bad address 'learn-app-green:8000'
smoke test failed for green, proxy unchanged
exit=1
$ curl -s localhost:18111
1.0
```

## Канареечный релиз

Канарейка (canary) — новая версия получает малую долю трафика; если метрики в порядке, доля растёт до 100%. В nginx доля задаётся весами:

```nginx
upstream app {
    server learn-app-blue:8000 weight=9;
    server learn-app-green:8000 weight=1;
}
server {
    listen 80;
    location / {
        proxy_pass http://app;
    }
}
```

```console
$ docker exec learn-proxy nginx -s reload && ./load.sh 1000
    901 1.0
     99 2.0
```

Около 10% запросов ушло на 2.0. Если на канарейке растут ошибки, пострадали десятая часть запросов, а откат — вернуть вес. Решение «продвигать или откатывать» принимается по метрикам — это автоматизируют в CI ([продвинутая теория](advanced.ru.md#автоматический-анализ-канарейки)).

## Откат

- Blue-green — переключить обратно; старая среда ещё жива.
- Канарейка — убрать вес новой версии.
- Rolling update — `kubectl rollout undo deployment/<name>`: Deployment возвращается к прошлому ReplicaSet (по умолчанию хранится 10 старых).
- Во всех случаях откат кода **не откатывает базу данных** — см. [миграции](advanced.ru.md#миграции-бд-expand-и-contract).

## Частые ошибки

- Smoke test через прокси, который ещё смотрит на старую версию.
- Канарейка без метрик: «подождали 10 минут, вроде нормально».
- Откат вручную, по памяти, в момент аварии.
- Несовместимая миграция БД в той же выкладке, что и код.
- Сессии и кэши в памяти одной среды: после переключения пользователи разлогинены.

## Аналогия: замена ламп в зале

Recreate — выключить свет во всём зале и заменить все лампы. Rolling — менять лампы по рядам, пока зал остаётся освещённым. Blue-green — построить рядом второй зал с новыми лампами и перевести людей одним переходом, оставив старый на случай жалоб. Canary — сначала пустить в новый ряд десять человек и спросить, не режет ли глаза.

```mermaid
flowchart LR
  subgraph rolling
    R1[v1 v1 v1 v1] --> R2[v2 v2 v1 v1] --> R3[v2 v2 v2 v2]
  end
  subgraph canary
    C1[10% v2] --> C2[25% v2] --> C3[100% v2]
    C2 -.errors high.-> CB[roll back to v1]
  end
```

## Сценарий: четыре стратегии в модели

`recreate` показывает окно с нулевой ёмкостью. `rolling` заменяет копии партиями и печатает число старых и новых копий после каждой партии. `blue_green` переключает маршрутизатор целиком и остаётся на старой среде при неудачной проверке. `canary` повышает долю трафика по ступеням и откатывается, если доля ошибок новой версии выше предела. В конце сравнивается число пользователей, затронутых ошибкой. Скрипт `strategies.py` использует только стандартную библиотеку (Python 3.13):

```python
import random

def recreate(replicas):
    """Stop all, start all: a window with zero capacity."""
    return [("old stopped", 0), ("new started", replicas)]

def rolling(replicas, batch=2):
    """Replace copies in batches; capacity never drops to zero."""
    pods, steps = ["v1"] * replicas, []
    for i in range(0, replicas, batch):
        for j in range(i, min(i + batch, replicas)):
            pods[j] = "v2"
        steps.append((pods.count("v1"), pods.count("v2")))
    return steps

def blue_green(live, new_ok):
    """Switch the router in one step; the old environment stays for instant rollback."""
    router = "green" if new_ok else live
    return router

def canary(observed, limit=0.05, steps=(10, 25, 50, 100)):
    """Raise the share of traffic step by step; abort when the new version exceeds the error limit."""
    for share, rate in zip(steps, observed):
        if rate > limit:
            return f"rolled back at {share}% (error rate {rate:.0%} > {limit:.0%})"
    return "promoted to 100%"

print("recreate:", recreate(4))
print("rolling (v1, v2) after each batch:", rolling(6))
print("blue-green ok :", blue_green("blue", True), "| failed check:", blue_green("blue", False))
print("canary healthy:", canary([0.01, 0.01, 0.02, 0.01]))
print("canary broken :", canary([0.01, 0.20, 0.20, 0.20]))

# How many users would see the bad version?
random.seed(7)
def users_hit(strategy_share, n=1000):
    return sum(random.random() < strategy_share for _ in range(n))
print("users hitting a bug: all-at-once", users_hit(1.0), "| canary 10%", users_hit(0.10))
```

```text
recreate: [('old stopped', 0), ('new started', 4)]
rolling (v1, v2) after each batch: [(4, 2), (2, 4), (0, 6)]
blue-green ok : green | failed check: blue
canary healthy: promoted to 100%
canary broken : rolled back at 25% (error rate 20% > 5%)
users hitting a bug: all-at-once 1000 | canary 10% 104
```

### Разбор

- Recreate: между остановкой старых и запуском новых ёмкость равна нулю (`old stopped`, 0) — это простой. Rolling: после каждой партии работают обе версии (`(4, 2)`, `(2, 4)`, затем `(0, 6)`), но ёмкость не падает до нуля; пока идёт выпуск, код обязан работать рядом со старой версией (совместимость API и схемы данных).
- Blue-green: при успешной проверке маршрутизатор переключается на `green`, при неудаче остаётся на `blue` — откат равен обратному переключению. Цена — вдвое больше ресурсов на время выпуска.
- Canary: здоровая версия дошла до 100%, а при росте ошибок до 20% откат произошёл на ступени 25% (`rolled back at 25%`). Для 1000 запросов все сразу затронули бы 1000 пользователей, а канарейка в 10% — около 100 (`104`): охват плохого выпуска ограничен.

## Когда что использовать

| Стратегия | Подходит | Не подходит, лучше |
|---|---|---|
| recreate | допустим простой, версии несовместимы | сервис без окон обслуживания |
| rolling update | большинство сервисов, версии совместимы | несовместимая схема данных: blue-green |
| blue-green | нужен мгновенный откат, ресурсы есть | дорогая инфраструктура, общее хранилище с миграциями |
| canary | большой трафик, есть метрики и алерты | мало трафика: выводы статистически слабы |

Сравнение: переключатели функций (feature flags) отделяют релиз от развёртывания: код выкатывается выключенным и включается постепенно. Автоматический откат по метрикам опирается на наблюдаемость ([трек «Наблюдаемость»](../../../observability/overview.ru.md)). Декларативное управление развёртыванием — в [GitOps](../13-gitops/basics.ru.md).

## Попробуйте сами

1. Вызовите `rolling(6, batch=3)`. Какие шаги получатся?
2. Вызовите `canary([0.01, 0.01, 0.01, 0.2])`. На какой ступени произойдёт откат?
3. Почему при rolling update нужна обратная совместимость?

<details>
<summary>Ответы</summary>

1. `[(3, 3), (0, 6)]`: большая партия ускоряет выпуск, но сильнее уменьшает запас ёмкости.
2. На ступени 100%: ошибки выросли только на последней, и плохая версия уже обслужила половину трафика. Чем реже проверки, тем поздней обнаруживается проблема.
3. Во время выпуска старые и новые копии одновременно работают с одной базой и одним API; если новая версия ломает формат данных, старые копии начнут выдавать ошибки.

</details>

## Итоги

- Развёртывание — установка версии, релиз — доступность её пользователям; их можно разделять.
- Recreate прост, но с простоем; rolling не останавливает сервис, но две версии работают вместе.
- Blue-green даёт мгновенный откат за счёт удвоенных ресурсов.
- Canary ограничивает охват ошибки и опирается на метрики для автоматического отката.

**Дальше:** вопрос, как хранить описание нужного состояния окружений и применять его автоматически, решает следующий подход — в модуле [«GitOps»](../13-gitops/basics.ru.md); сначала — [GitLab CI/CD](../12-gitlab-ci/basics.ru.md) как вторая система конвейеров.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): анализ канарейки в CI, feature flags, миграции
- [Kubernetes: Deployments](../../../kubernetes/modules/05-deployments/overview.ru.md)
- [Docker: сети](../../../docker/modules/05-networking/overview.ru.md) — как контейнеры находят друг друга по имени

## Источники

- [Martin Fowler: BlueGreenDeployment](https://martinfowler.com/bliki/BlueGreenDeployment.html)
- [Martin Fowler: CanaryRelease](https://martinfowler.com/bliki/CanaryRelease.html)
- [Kubernetes: Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
- [nginx: Controlling nginx](https://nginx.org/en/docs/control.html)
- [nginx: ngx_http_upstream_module — server weight](https://nginx.org/en/docs/http/ngx_http_upstream_module.html#server)
