---
title: "13 · Эксплуатация: базовая теория"
lang: ru
track: fastapi
kind: module
doc: basics
slug: 13-production
part: 3
tags: [fastapi, uvicorn, deployment, graceful-shutdown, structured-logging, opentelemetry, health-check, docker]
versions: "FastAPI 0.170, Uvicorn 0.58; Python 3.12+; Linux"
status: draft
updated: 2026-12-31
---

# 13 · Эксплуатация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [структура приложения](../10-project-structure/basics.ru.md), [асинхронность](../06-async-and-concurrency/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

На ноутбуке `fastapi dev` перезапускается сам и показывает ошибки целиком. В рабочей среде нужно другое: занять все ядра, не терять запросы при обновлении и сообщать платформе о своём состоянии. К концу модуля читатель умеет:

- запустить несколько процессов и понимает, чего они не делят;
- отличить живость от готовности;
- остановить сервер без потерянных ответов.

## Модель: смена в чайной

Процесс — продавец за прилавком. Два продавца обслуживают вдвое больше покупателей, но записи в личном блокноте каждого видит только он сам. Общее хранится в общей книге — базе. Перед закрытием продавец не бросает начатый заказ: он вешает табличку «закрыто», доделывает чай и только потом уходит.

```mermaid
flowchart LR
  C[clients] --> P[proxy or balancer]
  P --> W1[process 1]
  P --> W2[process 2]
  W1 --> D[(database)]
  W2 --> D
```

## Подготовка

Нужны Linux или WSL, Python 3.12+ и `curl`:

```bash
python -m pip install "fastapi" "uvicorn[standard]"
```

Файл `main.py` — приложение с проверками состояния, счётчиком и медленным адресом:

```python
import asyncio
import os
from contextlib import asynccontextmanager

from fastapi import FastAPI, Response

orders = 0  # lives in the memory of one process


@asynccontextmanager
async def lifespan(app: FastAPI):
    app.state.ready = True  # here: open the pool, warm the cache
    yield
    print(f"process closed its resources, orders accepted: {orders}", flush=True)


app = FastAPI(lifespan=lifespan)


@app.get("/health/live")
async def live():
    return {"status": "alive"}


@app.get("/health/ready")
async def ready(response: Response):
    if not app.state.ready:
        response.status_code = 503
    return {"ready": app.state.ready}


@app.post("/orders")
async def place():
    global orders
    orders += 1
    return {"process": os.getpid(), "orders": orders}


@app.get("/slow")
async def slow():
    await asyncio.sleep(2)
    return {"tea": "brewed"}
```

## Несколько процессов

```bash
uvicorn main:app --port 8131 --workers 2 --log-level warning &
server=$!
until curl -sf -o /dev/null http://127.0.0.1:8131/health/ready; do sleep 0.2; done  # wait until it is ready
for i in $(seq 40); do curl -s -X POST http://127.0.0.1:8131/orders; echo; done > answers.txt
echo "processes that answered: $(grep -o '"process":[0-9]*' answers.txt | sort -u | wc -l)"
echo "sent 40 orders, the counters reached:" $(sed 's/[{}"]//g; s/process://; s/orders://' answers.txt | sort -t, -k1,1 -k2,2n | awk -F, '{last[$1]=$2} END {for (p in last) {sum+=last[p]; print last[p]} print "in total", sum}')
kill $server; wait $server; echo "exit code $?"
```

```text
processes that answered: 2
sent 40 orders, the counters reached: 18 22 in total 40
process closed its resources, orders accepted: 18
process closed its resources, orders accepted: 22
exit code 0
```

Разбор:

- `--workers 2` запускает два независимых процесса. Соединения между ними распределяет ядро системы.
- Счётчик `orders` у каждого свой: ни один не дошёл до сорока, лишь сумма верна. Поэтому счётчики, сеансы и кэш в переменных Python в рабочей среде ошибочны. Их место — база или [Redis](../../../redis/overview.ru.md).
- При остановке каждый процесс выполнил свою часть `lifespan`.

## Живость и готовность

| Проверка | Вопрос | Что делает платформа при отказе |
|---|---|---|
| `/health/live` | процесс не завис? | перезапускает |
| `/health/ready` | можно слать запросы? | убирает из балансировки |

Живость не проверяет базу: если база упала, перезапуск всех процессов ничего не исправит.

## Мягкая остановка

```bash
uvicorn main:app --port 8132 --log-level warning --timeout-graceful-shutdown 10 &
server=$!
until curl -sf -o /dev/null http://127.0.0.1:8132/health/ready; do sleep 0.2; done  # wait until it is ready
curl -s http://127.0.0.1:8132/slow &
client=$!
sleep 0.5
kill -TERM $server  # the platform asks the server to stop in the middle of a request
sleep 0.5
curl -s http://127.0.0.1:8132/health/live || echo "new requests are refused"
wait $client; echo  # the answer to the first request
wait $server || echo "exit code $?"
```

```text
new requests are refused
{"tea":"brewed"}
process closed its resources, orders accepted: 0
exit code 143
```

Разбор: сигнал пришёл посреди медленного запроса. Новое соединение получило отказ, начатый запрос получил ответ, затем выполнился код после `yield`. Код 143 означает «завершён сигналом TERM» — для остановки это норма. `--timeout-graceful-shutdown` ограничивает ожидание: без него бесконечный поток не даст серверу закончить.

## Когда использовать

| Критерий | `--workers N` | Много контейнеров | Gunicorn с `uvicorn-worker` |
|---|---|---|---|
| где | одна машина | Kubernetes и облака | одна машина |
| перезапуск упавшего | да | да, платформой | да |
| перезапуск после N запросов | `--limit-max-requests` | то же | `--max-requests` |

## Попробуйте сами

<details>
<summary>Уберите `--timeout-graceful-shutdown` и остановите сервер во время запроса на минуту.</summary>


Сервер будет ждать всю минуту. Платформа ждёт меньше (Kubernetes — 30 секунд) и убьёт процесс.


</details>

<details>
<summary>Запустите `--workers 2` вместе с `--reload`.</summary>


Uvicorn предупредит, что `--workers` не действует: перезагрузка — для разработки.


</details>

## Ошибки новичка

- ❌ Счётчик или кэш в глобальной переменной → ✅ общее хранилище.
- ❌ `--reload` на сервере → ✅ только при разработке.
- ❌ Проверка базы в живости → ✅ в готовности.
- ❌ `CMD uvicorn …` строкой в Dockerfile → ✅ списком, иначе сигнал получит оболочка.

## Итоги

- Процессы дают ядра и не делят память.
- Готовность управляет трафиком, живость — перезапуском.
- Мягкая остановка завершает начатое.

**Дальше:** трек пройден; продолжение — [наблюдаемость](../../../observability/overview.ru.md) и [Kubernetes](../../../kubernetes/overview.ru.md).

## Связанные материалы

- [Асинхронность и конкурентность](../06-async-and-concurrency/overview.ru.md)
- [Структура приложения](../10-project-structure/overview.ru.md)
- [Развёртывание Django](../../../django/modules/13-deployment/overview.ru.md)
- [Многоэтапная сборка](../../../docker/modules/07-multi-stage-and-buildkit/overview.ru.md)
- [Инструментирование приложений](../../../observability/modules/09-instrumenting-applications/overview.ru.md)
- [Поставка сервиса на Rust](../../../rust-web/modules/12-delivery/overview.ru.md)

## Источники

- [FastAPI: deployment concepts](https://fastapi.tiangolo.com/deployment/concepts/)
- [Uvicorn: settings](https://www.uvicorn.org/settings/)
