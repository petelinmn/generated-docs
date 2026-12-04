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
updated: 2026-12-04
---

# Стратегии развёртывания: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [06 · Секреты и окружения](../06-secrets-and-environments/basics.ru.md). Примеры запускались на Docker 29 с образами `nginx:1.27-alpine` и `python:3.12-alpine`; контейнеры названы `learn-*`, прокси слушает свободный порт 18111. Вывод — из реальных запусков.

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
