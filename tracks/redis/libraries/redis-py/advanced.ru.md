---
title: "redis-py: продвинутый уровень"
lang: ru
track: redis
kind: library
doc: advanced
slug: redis-py
part: 2
tags: [redis-py, redis, pipeline, transactions, lua, pubsub, connection-pool]
versions: "Redis 8.12.2; redis-py 8.2.0; Python 3.14"
status: draft
updated: 2026-12-10
---

# redis-py: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md); [07 · Транзакции и скрипты](../../modules/07-transactions-and-scripting/overview.ru.md); [08 · Pub/Sub и потоки](../../modules/08-pubsub-and-streams/overview.ru.md) · **Время:** ~1,5 ч

Все выводы получены на Redis 8.12.2 и redis-py 8.2.0 на Python 3.14.

```python
import redis, time
r = redis.Redis(host="127.0.0.1", decode_responses=True)
r.flushall()
```

## Пул подключений

Каждый объект `Redis` создаёт свой `ConnectionPool`. Команда берёт свободное подключение из пула, выполняется и возвращает его обратно, поэтому один клиент можно безопасно использовать из нескольких потоков. Если нескольким клиентам нужен общий пул (например, с разными `decode_responses`), его создают явно:

```python
pool = redis.ConnectionPool(host="127.0.0.1", port=6379, max_connections=20, decode_responses=True)
a = redis.Redis(connection_pool=pool)
b = redis.Redis(connection_pool=pool)
a.set("shared", "yes")
print(b.get("shared"), a.connection_pool is b.connection_pool, pool.max_connections)
```

```text
yes True 20
```

Когда все `max_connections` заняты, обычный `ConnectionPool` выбрасывает `MaxConnectionsError` (`Too many connections`); `BlockingConnectionPool` вместо этого ждёт освобождения до `timeout` секунд (по умолчанию 20, `max_connections` — 50).

## Конвейер (pipeline)

Каждая команда — это сетевой обмен: запрос и ожидание ответа. Конвейер накапливает команды на клиенте и отправляет их одним пакетом, а `execute()` возвращает список ответов в том же порядке:

```python
pipe = r.pipeline()
pipe.set("a", 1).incr("a").get("a")
print(pipe.execute())
```

```text
[True, 2, '2']
```

По умолчанию `pipeline()` оборачивает команды в `MULTI`/`EXEC` (`transaction=True`): другие клиенты не вклинятся между ними. Если атомарность не нужна, `pipeline(transaction=False)` просто экономит сетевые обмены.

Ошибка внутри транзакции **не откатывает** остальные команды: Redis выполняет всё, что поставлено в очередь, а клиент выбрасывает первую ошибку.

```python
pipe = r.pipeline()
pipe.set("c", "text").incr("c").set("d", "after")
try:
    pipe.execute()
except redis.ResponseError as e:
    print(e)
print(r.get("d"))

pipe = r.pipeline()
pipe.set("c", "text").incr("c").set("d", "again")
print(pipe.execute(raise_on_error=False))
```

```text
Command # 2 (INCRBY c 1) of pipeline caused error: value is not an integer or out of range
after
[True, server:ResponseError, True]
```

Команда `d` выполнилась, хотя `execute()` выбросил исключение. С `raise_on_error=False` ошибки приходят в списке результатов объектами исключений (`server:ResponseError` — их `repr`) вместо исключения.

## Оптимистичные транзакции: `WATCH`

Чтобы прочитать значение, вычислить новое и записать его атомарно, нужен `WATCH`: если наблюдаемый ключ изменится до `EXEC`, транзакция не выполнится. Помощник `transaction()` сам повторяет попытку при конфликте:

```python
r.set("balance", 100)

def withdraw(pipe):
    balance = int(pipe.get("balance"))  # immediate mode: runs now
    pipe.multi()                        # from here on: queued
    pipe.set("balance", balance - 30)

print(r.transaction(withdraw, "balance"), r.get("balance"))
```

```text
[True] 70
```

Вручную: после `pipe.watch(...)` команды выполняются сразу, `pipe.multi()` начинает очередь, а при конфликте `execute()` выбрасывает `WatchError`:

```python
pipe = r.pipeline()
pipe.watch("balance")
current = int(pipe.get("balance"))
r.set("balance", 0)                     # another client changes the key
pipe.multi()
pipe.set("balance", current - 30)
try:
    pipe.execute()
except redis.WatchError as e:
    print("WatchError:", e)
print(r.get("balance"))
```

```text
WatchError: Watched variable changed.
0
```

## Скрипты Lua

`register_script` возвращает вызываемый объект. Он отправляет скрипт через `EVALSHA` по хешу SHA1, а если сервер скрипта не знает (`NOSCRIPT` — например, после перезапуска), сам загружает его и повторяет вызов:

```python
add = r.register_script("return redis.call('INCRBY', KEYS[1], ARGV[1])")
print(add(keys=["counter"], args=[5]))
r.script_flush()                        # the server forgets every script
print(add(keys=["counter"], args=[5]))
```

```text
5
10
```

Скрипт выполняется атомарно, и в отличие от `WATCH` в нём можно ветвиться по прочитанным значениям без повторов. Примеры — в рецептах [ограничителя частоты](../../recipes/rate-limiter/overview.ru.md) и [распределённой блокировки](../../recipes/distributed-lock/overview.ru.md).

## Pub/Sub

`pubsub()` создаёт отдельный объект с собственным подключением: подписанное подключение не может выполнять обычные команды.

```python
ps = r.pubsub()
ps.subscribe("news")
print(ps.get_message(timeout=1))       # subscription confirmation

r.publish("news", "hello")
msg = None
while msg is None:
    msg = ps.get_message(timeout=1)
print(msg)
ps.close()
```

```text
{'type': 'subscribe', 'pattern': None, 'channel': 'news', 'data': 1}
{'type': 'message', 'pattern': None, 'channel': 'news', 'data': 'hello'}
```

- `get_message(timeout=…)` возвращает сообщение или `None`; `listen()` — блокирующий генератор.
- `pubsub(ignore_subscribe_messages=True)` скрывает подтверждения подписки, но `get_message` всё равно возвращает `None`, когда прочитал такое подтверждение, — поэтому выше цикл.
- `psubscribe("news.*")` — подписка по шаблону; `run_in_thread()` — обработчики в фоновом потоке.

Сообщение получают только те, кто подписан в момент публикации; для надёжной доставки есть потоки ([08 · Pub/Sub и потоки](../../modules/08-pubsub-and-streams/overview.ru.md)).

## Обход ключей: `scan_iter`

`scan_iter` — генератор поверх `SCAN`: он сам продвигает курсор и не блокирует сервер, в отличие от `keys()`. Есть аналоги для коллекций: `hscan_iter`, `sscan_iter`, `zscan_iter`.

```python
for i in range(5):
    r.set(f"session:{i}", i)
print(sorted(r.scan_iter(match="session:*", count=100)))
print(sum(1 for _ in r.scan_iter(_type="STRING")))
```

```text
['session:0', 'session:1', 'session:2', 'session:3', 'session:4']
11
```

`count` — подсказка серверу о размере шага, `_type` фильтрует по типу. Ключ может встретиться дважды, поэтому обработка должна быть идемпотентной.

## Тайм-ауты и повторные попытки

| Параметр | Что задаёт | По умолчанию в 8.2.0 |
|---|---|---|
| `socket_connect_timeout` | ожидание подключения, с | 5 |
| `socket_timeout` | ожидание ответа на команду, с | 5 |
| `retry` | объект `Retry`: стратегия пауз и число повторов | `Retry(ExponentialWithJitterBackoff(base=0.01, cap=1), 10)` |
| `retry_on_error` | дополнительные исключения для повтора | `None` |
| `health_check_interval` | проверять подключение `PING`, если оно простаивало дольше, с | 0 (выкл.) |

`Retry` повторяет команду при `ConnectionError` и `TimeoutError` — то есть только сетевые сбои, а не ошибки сервера:

```python
from redis.retry import Retry
from redis.backoff import ExponentialBackoff

client = redis.Redis(
    host="127.0.0.1",
    socket_timeout=2,
    retry=Retry(ExponentialBackoff(cap=0.5, base=0.01), retries=3),
)
print(client.get_retry()._retries)
```

```text
3
```

Повтор безопасен для идемпотентных команд (`GET`, `SET`), но `INCR` после обрыва соединения может выполниться дважды: ответ потерялся, а команда на сервере уже прошла.

## Частые ошибки

- ❌ Считать, что ошибка в `pipeline()` откатывает транзакцию → ✅ Redis выполняет все команды из очереди; проверяйте результаты.
- ❌ Читать значение до `pipe.multi()` и писать без `WATCH` → ✅ `r.transaction(func, *keys)` или скрипт Lua.
- ❌ Ждать от `get_message()` сообщения с первого вызова → ✅ сначала приходит подтверждение подписки; читайте в цикле или используйте `listen()`.
- ❌ `r.keys("session:*")` на большой базе → ✅ `r.scan_iter(match=...)`.
- ❌ Ставить повтор на всё подряд → ✅ неидемпотентные команды при повторе могут выполниться дважды.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [07 · Транзакции и скрипты](../../modules/07-transactions-and-scripting/overview.ru.md); [08 · Pub/Sub и потоки](../../modules/08-pubsub-and-streams/overview.ru.md); [05 · Кэширование](../../modules/05-caching/overview.ru.md).
- Рецепты: [ограничитель частоты](../../recipes/rate-limiter/overview.ru.md); [распределённая блокировка](../../recipes/distributed-lock/overview.ru.md).
