---
title: "redis-py: экспертный уровень"
lang: ru
track: redis
kind: library
doc: expert
slug: redis-py
part: 2
tags: [redis-py, redis, resp3, asyncio, client-side-caching, redis-cluster, sentinel]
versions: "Redis 8.12.2; redis-py 8.2.0; Python 3.14"
status: draft
updated: 2026-12-10
---

# redis-py: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · [2. Продвинутый](advanced.ru.md) · **3. Экспертный** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая](basics.ru.md) и [продвинутая](advanced.ru.md) теория; [Python: asyncio](../../../python/modules/14-asyncio/overview.ru.md) · **Время:** ~2 ч

Все выводы получены на Redis 8.12.2 и redis-py 8.2.0 на Python 3.14.

```python
import redis, time, asyncio
r = redis.Redis(host="127.0.0.1", decode_responses=True)
r.flushall()
```

## Справочник

### Параметры `redis.Redis`

| Параметр | По умолчанию | Назначение |
|---|---|---|
| `host`, `port`, `db` | `"localhost"`, `6379`, `0` | адрес и номер базы |
| `username`, `password`, `credential_provider` | `None` | аутентификация (ACL); провайдер — для токенов с обновлением |
| `decode_responses` | `False` | декодировать ответы в `str` |
| `encoding`, `encoding_errors` | `"utf-8"`, `"strict"` | кодировка для декодирования и для `str`-аргументов |
| `socket_timeout`, `socket_connect_timeout` | `5`, `5` | тайм-ауты ответа и подключения, с |
| `socket_keepalive` | `True` | TCP keepalive |
| `retry` | `Retry(ExponentialWithJitterBackoff(base=0.01, cap=1), 10)` | повтор при `ConnectionError`/`TimeoutError` |
| `retry_on_error`, `retry_on_timeout` | `None`, `False` | дополнительные исключения для повтора |
| `health_check_interval` | `0` | `PING` перед командой, если подключение простаивало дольше, с |
| `max_connections` | `None` → пул создаётся с лимитом 100 | размер пула |
| `single_connection_client` | `False` | одно подключение без пула (не потокобезопасно) |
| `protocol` | `None` → RESP3 с откатом на RESP2 | версия протокола |
| `legacy_responses` | `True` | возвращать ответы в форме RESP2 |
| `cache_config` | `None` | кэш на стороне клиента (`CacheConfig`) |
| `client_name` | `None` | `CLIENT SETNAME` |
| `ssl`, `ssl_certfile`, `ssl_keyfile`, `ssl_ca_certs`, `ssl_cert_reqs`, … | выкл. | TLS (также схема `rediss://`) |
| `unix_socket_path` | `None` | Unix-сокет |
| `connection_pool` | `None` | готовый пул (остальные параметры подключения тогда игнорируются) |

### Классы

| Класс | Назначение |
|---|---|
| `redis.Redis` | синхронный клиент; потокобезопасен благодаря пулу |
| `redis.ConnectionPool`, `redis.BlockingConnectionPool` | пул; второй ждёт свободное подключение до `timeout` (20 с) |
| `Pipeline` (`r.pipeline()`) | конвейер; с `transaction=True` — `MULTI`/`EXEC` |
| `PubSub` (`r.pubsub()`) | подписки; своё подключение |
| `Script` (`r.register_script()`) | `EVALSHA` с автоматической загрузкой |
| `redis.asyncio.Redis` | асинхронный клиент с тем же API (`await`) |
| `redis.RedisCluster`, `redis.asyncio.RedisCluster` | клиент Redis Cluster: карта слотов, перенаправления |
| `redis.Sentinel` | поиск мастера и реплик через Sentinel |
| `redis.cache.CacheConfig` | настройки кэша на стороне клиента |

### Исключения

| Исключение | Когда |
|---|---|
| `RedisError` | базовый класс всех ошибок клиента |
| `ConnectionError` → `MaxConnectionsError`, `AuthenticationError` | нет подключения; пул исчерпан; неверные учётные данные |
| `TimeoutError` | сервер не ответил за `socket_timeout` |
| `ResponseError` | ошибка от сервера (`WRONGTYPE`, `ERR …`); подклассы — `NoScriptError`, `ReadOnlyError` и др. |
| `DataError` | значение нельзя отправить (`None`, `bool`, `list`) |
| `WatchError` | ключ под `WATCH` изменился до `EXEC` |

## Внутреннее устройство

### RESP3 по умолчанию и форма ответов

Начиная с redis-py 8.0 клиент по умолчанию открывает подключение командой `HELLO 3` и работает по RESP3. Если сервер или прокси `HELLO` не понимает, клиент откатывается на RESP2 и пишет предупреждение. При этом `legacy_responses=True` сохраняет прежнюю, RESP2-совместимую форму ответов, чтобы старый код не сломался. Явное `protocol=3` или `legacy_responses=False` включает единую новую форму:

```python
r.zadd("z", {"a": 1, "b": 2})
for kw in ({}, {"protocol": 3}, {"protocol": 2}, {"legacy_responses": False}):
    c = redis.Redis(host="127.0.0.1", decode_responses=True, **kw)
    print(kw, c.client_info()["resp"], c.zrange("z", 0, -1, withscores=True))
```

```text
{} 3 [('a', 1.0), ('b', 2.0)]
{'protocol': 3} 3 [['a', 1.0], ['b', 2.0]]
{'protocol': 2} 2 [('a', 1.0), ('b', 2.0)]
{'legacy_responses': False} 3 [['a', 1.0], ['b', 2.0]]
```

Для новых проектов документация redis-py рекомендует `legacy_responses=False`: форма ответов тогда не зависит от протокола.

### Как команда становится объектом Python

Метод (`r.zrange(...)`) собирает аргументы и вызывает `execute_command`. Тот берёт подключение из пула, кодирует команду в массив RESP, читает ответ парсером (на чистом Python или `hiredis`, если он установлен) и пропускает результат через **функцию обратного вызова ответа** (response callback) для этой команды: она превращает `OK` в `True`, плоский список `HGETALL` в `dict`, оценки `ZRANGE` в `float`. Набор таких функций выбирается по сочетанию `protocol` и `legacy_responses` — отсюда разные формы выше.

### Кэш на стороне клиента

С `cache_config` клиент хранит ответы на чтения в своей памяти и включает на сервере отслеживание ключей (`CLIENT TRACKING`). Когда ключ меняет кто угодно, сервер присылает push-сообщение об инвалидации, и запись удаляется из кэша. Это требует RESP3 (в 8.x он и так по умолчанию):

```python
from redis.cache import CacheConfig

writer = redis.Redis(host="127.0.0.1", decode_responses=True)
cached = redis.Redis(host="127.0.0.1", decode_responses=True, cache_config=CacheConfig(max_size=1000))
writer.set("price", 10)
print(cached.get("price"), cached.get("price"), cached.get_cache().size)
writer.set("price", 12)
time.sleep(0.05)
print(cached.get("price"))
```

```text
10 10 1
12
```

Второй `get` обслужен из памяти процесса без сетевого обмена. По умолчанию `CacheConfig` хранит до 10 000 записей и вытесняет по LRU.

### Асинхронный клиент

`redis.asyncio` повторяет API, но методы — корутины. Конвейер и закрытие — через `async with` / `await ...aclose()`:

```python
import redis.asyncio as aioredis

async def main():
    ar = aioredis.Redis(host="127.0.0.1", decode_responses=True)
    await ar.set("hits", 1)
    print(await ar.incr("hits"))
    async with ar.pipeline() as pipe:
        pipe.incr("hits").get("hits")
        print(await pipe.execute())
    await ar.aclose()

asyncio.run(main())
```

```text
2
[3, '3']
```

Синхронный клиент внутри цикла событий блокирует весь цикл на время сетевого обмена — в асинхронном коде используйте `redis.asyncio`.

### Кластер и Sentinel

`RedisCluster` при подключении читает карту слотов (`CLUSTER SLOTS`), сам отправляет каждую команду на узел, владеющий слотом ключа, и обновляет карту по ответам `MOVED`/`ASK`. На одиночном сервере он не запустится:

```python
try:
    redis.RedisCluster(host="127.0.0.1", port=6379)
except redis.RedisClusterException as e:
    print(e)
```

```text
Redis Cluster cannot be connected. Please provide at least one reachable node: Cluster mode is not enabled on this node
```

`Sentinel([("host", 26379)]).master_for("mymaster")` возвращает клиента, который узнаёт адрес текущего мастера у Sentinel и переподключается после переключения; `slave_for(...)` — клиента для реплик. Подробнее — [09 · Репликация и Sentinel](../../modules/09-replication-and-sentinel/overview.ru.md) и [10 · Кластер](../../modules/10-cluster/overview.ru.md).

## Подвохи

### 1. Форма ответа меняется вместе с параметрами клиента

См. таблицу выше: тот же `zrange(..., withscores=True)` возвращает кортежи или списки в зависимости от `protocol` и `legacy_responses`. Код вида `for member, score in ...` работает с обоими, а `isinstance(x, tuple)` или сравнение с `[("a", 1.0)]` — нет. Фиксируйте параметры явно и не меняйте их без проверки кода, разбирающего ответы.

### 2. `decode_responses=True` и двоичные данные

```python
raw = redis.Redis(host="127.0.0.1")
raw.set("img", b"\x89PNG\r\n\x1a\n")
try:
    r.get("img")
except UnicodeDecodeError as e:
    print("UnicodeDecodeError:", e.reason)
print(raw.get("img"))
```

```text
UnicodeDecodeError: invalid start byte
b'\x89PNG\r\n\x1a\n'
```

**Почему:** декодирование включается на весь клиент. Для двоичных значений (изображения, `pickle`, сжатые данные) заведите второй клиент без `decode_responses`.

### 3. Функция `transaction()` выполняется больше одного раза

```python
r.set("balance", 100)
calls = 0

def withdraw(pipe):
    global calls
    calls += 1
    balance = int(pipe.get("balance"))
    if calls == 1:
        r.incr("balance")               # a concurrent change on the first try
    pipe.multi()
    pipe.set("balance", balance - 30)

print(r.transaction(withdraw, "balance"), r.get("balance"), calls)
```

```text
[True] 71 2
```

**Почему:** при `WatchError` помощник вызывает функцию заново. Побочные эффекты внутри неё (письмо, запись в лог, вызов API) повторятся. Внутри — только чтение и постановка команд в очередь.

### 4. Ошибка внутри `MULTI` не откатывает транзакцию

Разобрано в [продвинутой теории](advanced.ru.md#конвейер-pipeline): после ошибки одной команды остальные выполняются, а `execute()` выбрасывает исключение. Отката в Redis нет — проверяйте данные до транзакции (`WATCH`) или пишите скрипт.

### 5. Пустая коллекция и отсутствующий ключ неразличимы

```python
print(r.hgetall("nope"), r.lrange("nope", 0, -1), r.smembers("nope"), r.exists("nope"))
```

```text
{} [] set() 0
```

**Почему:** в Redis не бывает пустых коллекций — ключ удаляется вместе с последним элементом. Нужен признак «объект существует, но пуст» — храните его отдельно.

### 6. Клиент и `fork`

Подключения пула — это сокеты процесса. После `fork` (например, `multiprocessing` с методом `fork` или gunicorn с `--preload`, который загружает приложение до создания рабочих процессов) родитель и потомок не должны делить одно подключение. redis-py проверяет PID и в дочернем процессе открывает новые подключения, но надёжнее создавать клиента уже после `fork`.

### 7. Повтор неидемпотентной команды

Повтор по умолчанию (10 попыток с экспоненциальной паузой) срабатывает на `ConnectionError`/`TimeoutError`. Если ответ на `INCR` или `LPUSH` потерялся по тайм-ауту, а команда на сервере уже выполнилась, повтор применит её второй раз. Для таких операций используйте идемпотентные ключи или скрипты с проверкой.

## Компромиссы и альтернативы

| Вариант | Когда | Цена |
|---|---|---|
| `redis.Redis` | синхронный код, потоки | блокирует цикл событий в async-коде |
| `redis.asyncio.Redis` | asyncio-приложения (FastAPI, aiohttp) | всё — корутины, нужен `await` |
| `RedisCluster` | Redis Cluster | многоключевые команды — только в одном слоте (хеш-теги `{...}`) |
| `cache_config` | частые чтения редко меняющихся ключей | память процесса, RESP3, пуш-инвалидация с небольшой задержкой |
| `hiredis` | большие ответы, высокая нагрузка | нативное расширение |
| ORM `redis-om-python` | модели и поиск поверх JSON/Search | ещё одна зависимость и абстракция |

## Вопросы с собеседований

<details><summary>1. Почему `r.get("k")` вернул `b'v'`, а не `'v'`?</summary>

По умолчанию `decode_responses=False`: Redis хранит байты, и клиент их не декодирует. Включите `decode_responses=True` или декодируйте сами.

</details>

<details><summary>2. Можно ли один клиент `Redis` использовать из нескольких потоков?</summary>

Да: каждая команда берёт подключение из пула и возвращает его. Не потокобезопасны объекты `PubSub` и `Pipeline` и клиент с `single_connection_client=True`.

</details>

<details><summary>3. Чем `pipeline()` отличается от `pipeline(transaction=False)`?</summary>

Оба отправляют команды одним пакетом. По умолчанию они ещё обёрнуты в `MULTI`/`EXEC` и выполняются без вклинивания чужих команд; с `transaction=False` — просто конвейер.

</details>

<details><summary>4. Ловушка: в транзакции одна команда упала. Что стало с остальными?</summary>

Выполнились: Redis не откатывает `MULTI`/`EXEC`. `execute()` выбрасывает первую ошибку, а с `raise_on_error=False` возвращает её в списке результатов.

</details>

<details><summary>5. Как атомарно прочитать значение и записать новое на его основе?</summary>

`WATCH` + `MULTI`/`EXEC` (`r.transaction(func, *keys)` с автоматическим повтором) или скрипт Lua (`register_script`). Скрипт обходится без повторов и сетевых обменов.

</details>

<details><summary>6. Что делает `register_script`, если сервер перезапустили?</summary>

Вызов идёт через `EVALSHA`; на ответ `NOSCRIPT` объект `Script` сам загружает исходник и повторяет вызов.

</details>

<details><summary>7. Почему `get_message()` вернул `None`, хотя сообщение опубликовано?</summary>

Сначала читается подтверждение подписки; с `ignore_subscribe_messages=True` оно скрывается, но вызов всё равно возвращает `None`. Плюс сообщение может ещё не дойти. Читайте в цикле с `timeout` или через `listen()`.

</details>

<details><summary>8. Какой протокол использует redis-py 8 по умолчанию?</summary>

RESP3 (`HELLO 3`) с откатом на RESP2, если сервер не поддерживает `HELLO`. Форма ответов при этом остаётся RESP2-совместимой, пока `legacy_responses=True`.

</details>

<details><summary>9. Как работает кэш на стороне клиента и чем он рискует?</summary>

Клиент кэширует ответы на чтения и подписывается на инвалидации (`CLIENT TRACKING`, push-сообщения RESP3). Риск — короткое окно, когда кэш ещё не получил инвалидацию, и расход памяти процесса.

</details>

<details><summary>10. Чем опасен повтор команд по умолчанию?</summary>

Повторяются команды после сетевых ошибок и тайм-аутов. Неидемпотентная команда (`INCR`, `LPUSH`) могла уже выполниться — повтор применит её дважды.

</details>

<details><summary>11. Почему в асинхронном приложении нельзя использовать `redis.Redis`?</summary>

Его вызовы блокируют поток, а значит и весь цикл событий: остальные корутины ждут сетевой обмен. Нужен `redis.asyncio.Redis`.

</details>

<details><summary>12. Что нужно учесть при переходе с одиночного Redis на `RedisCluster`?</summary>

Многоключевые команды, транзакции и скрипты работают только с ключами одного слота: используйте хеш-теги (`{user:1}:cart`). Номер базы (`db`) в кластере только 0. Клиент сам следует `MOVED`/`ASK`.

</details>

## Шпаргалка

```text
connect   redis.Redis(host, port, db, decode_responses=True)  | from_url("redis://...")
bytes     decode_responses=False → b'...' ; None for missing keys
batch     p = r.pipeline(); p.cmd()...; p.execute()           (MULTI/EXEC by default)
cas       r.transaction(func, *watched_keys)                  (func may run again)
script    s = r.register_script(lua); s(keys=[...], args=[...])
pubsub    ps = r.pubsub(); ps.subscribe(ch); ps.get_message(timeout=1)
iterate   r.scan_iter(match="p:*", count=100)
retry     Retry(ExponentialBackoff(), retries=3) ; idempotent commands only
async     redis.asyncio.Redis(...); await ...; await r.aclose()
resp3     protocol=3 | legacy_responses=False ; cache_config=CacheConfig()
```

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md); самопроверка: [квиз](quiz.ru.md), [упражнения](exercises.ru.md).
- [09 · Репликация и Sentinel](../../modules/09-replication-and-sentinel/overview.ru.md); [10 · Кластер](../../modules/10-cluster/overview.ru.md); [15 · Внутреннее устройство](../../modules/15-internals/overview.ru.md).
- Другие треки: [Python: asyncio](../../../python/modules/14-asyncio/overview.ru.md).

## Источники

- [redis-py documentation](https://redis.readthedocs.io/en/stable/), [Connections](https://redis.readthedocs.io/en/stable/connections.html)
- [Unified responses migration guide](https://redis.readthedocs.io/en/stable/unified_responses.html), [RESP3 features](https://redis.readthedocs.io/en/stable/resp3_features.html)
- [Redis: Python client guide](https://redis.io/docs/latest/develop/clients/redis-py/), [Client-side caching](https://redis.io/docs/latest/develop/clients/client-side-caching/)
- [Исходный код redis-py](https://github.com/redis/redis-py)
